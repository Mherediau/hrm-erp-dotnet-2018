using System;
using System.Collections.Generic;
using System.Linq;
using HRM.Data.Entities;
using HRM.Data.Repositories;

namespace HRM.Business.Services
{
    public interface ILeaveService
    {
        LeaveApplication GetLeaveById(int id);
        IEnumerable<LeaveApplication> GetLeavesByEmployee(int employeeId);
        IEnumerable<LeaveApplication> GetPendingLeaves(int managerId);
        LeaveApplication ApplyLeave(LeaveApplication leave);
        bool ApproveLeave(int leaveId, int approverId, string comments);
        bool RejectLeave(int leaveId, int approverId, string comments);
        bool CancelLeave(int leaveId);
        LeaveBalance GetLeaveBalance(int employeeId, int leaveTypeId, int year);
        IEnumerable<LeaveBalance> GetEmployeeLeaveBalances(int employeeId, int year);
        bool UpdateLeaveBalance(int employeeId, int leaveTypeId, int year, decimal days);
    }

    public class LeaveService : ILeaveService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LeaveService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public LeaveApplication GetLeaveById(int id)
        {
            return _unitOfWork.LeaveApplications.GetById(id);
        }

        public IEnumerable<LeaveApplication> GetLeavesByEmployee(int employeeId)
        {
            return _unitOfWork.LeaveApplications
                .Find(l => l.EmployeeID == employeeId)
                .OrderByDescending(l => l.CreatedAt);
        }

        public IEnumerable<LeaveApplication> GetPendingLeaves(int managerId)
        {
            var subordinates = _unitOfWork.Employees
                .Find(e => e.ManagerID == managerId)
                .Select(e => e.EmployeeID);

            return _unitOfWork.LeaveApplications
                .Find(l => l.Status == LeaveStatus.Pending && subordinates.Contains(l.EmployeeID))
                .OrderBy(l => l.CreatedAt);
        }

        public LeaveApplication ApplyLeave(LeaveApplication leave)
        {
            if (leave == null)
                throw new ArgumentNullException(nameof(leave));

            var employee = _unitOfWork.Employees.GetById(leave.EmployeeID);
            if (employee == null)
                throw new InvalidOperationException("Employee not found.");

            var leaveType = _unitOfWork.LeaveTypes.GetById(leave.LeaveTypeID);
            if (leaveType == null)
                throw new InvalidOperationException("Leave type not found.");

            // Calculate leave days
            leave.Days = CalculateLeaveDays(leave.FromDate, leave.ToDate, leave.IsHalfDay);

            // Check leave balance
            var balance = GetLeaveBalance(leave.EmployeeID, leave.LeaveTypeID, DateTime.Now.Year);
            if (balance != null && balance.Available < leave.Days)
            {
                if (!leaveType.AllowNegativeBalance)
                    throw new InvalidOperationException("Insufficient leave balance.");
            }

            // Validate minimum notice period
            var daysDifference = (leave.FromDate - DateTime.Now).Days;
            if (daysDifference < leaveType.MinDaysNotice)
                throw new InvalidOperationException($"Minimum {leaveType.MinDaysNotice} days notice required.");

            leave.CreatedAt = DateTime.UtcNow;
            leave.Status = LeaveStatus.Pending;

            _unitOfWork.LeaveApplications.Add(leave);
            _unitOfWork.Complete();

            return leave;
        }

        public bool ApproveLeave(int leaveId, int approverId, string comments)
        {
            var leave = _unitOfWork.LeaveApplications.GetById(leaveId);
            if (leave == null)
                return false;

            if (leave.Status != LeaveStatus.Pending)
                throw new InvalidOperationException("Only pending leaves can be approved.");

            leave.Status = LeaveStatus.Approved;
            leave.ApprovedBy = approverId;
            leave.ApprovedDate = DateTime.UtcNow;
            leave.ApproverComments = comments;
            leave.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.LeaveApplications.Update(leave);

            // Update leave balance
            UpdateLeaveBalance(leave.EmployeeID, leave.LeaveTypeID, DateTime.Now.Year, -leave.Days);

            return _unitOfWork.Complete() > 0;
        }

        public bool RejectLeave(int leaveId, int approverId, string comments)
        {
            var leave = _unitOfWork.LeaveApplications.GetById(leaveId);
            if (leave == null)
                return false;

            if (leave.Status != LeaveStatus.Pending)
                throw new InvalidOperationException("Only pending leaves can be rejected.");

            leave.Status = LeaveStatus.Rejected;
            leave.ApprovedBy = approverId;
            leave.ApprovedDate = DateTime.UtcNow;
            leave.ApproverComments = comments;
            leave.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.LeaveApplications.Update(leave);
            return _unitOfWork.Complete() > 0;
        }

        public bool CancelLeave(int leaveId)
        {
            var leave = _unitOfWork.LeaveApplications.GetById(leaveId);
            if (leave == null)
                return false;

            if (leave.Status == LeaveStatus.Completed)
                throw new InvalidOperationException("Completed leaves cannot be cancelled.");

            var originalStatus = leave.Status;
            leave.Status = LeaveStatus.Cancelled;
            leave.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.LeaveApplications.Update(leave);

            // Restore leave balance if it was approved
            if (originalStatus == LeaveStatus.Approved)
            {
                UpdateLeaveBalance(leave.EmployeeID, leave.LeaveTypeID, DateTime.Now.Year, leave.Days);
            }

            return _unitOfWork.Complete() > 0;
        }

        public LeaveBalance GetLeaveBalance(int employeeId, int leaveTypeId, int year)
        {
            return _unitOfWork.LeaveBalances
                .SingleOrDefault(b => b.EmployeeID == employeeId &&
                                     b.LeaveTypeID == leaveTypeId &&
                                     b.Year == year);
        }

        public IEnumerable<LeaveBalance> GetEmployeeLeaveBalances(int employeeId, int year)
        {
            return _unitOfWork.LeaveBalances
                .Find(b => b.EmployeeID == employeeId && b.Year == year);
        }

        public bool UpdateLeaveBalance(int employeeId, int leaveTypeId, int year, decimal days)
        {
            var balance = GetLeaveBalance(employeeId, leaveTypeId, year);

            if (balance == null)
            {
                // Create new balance
                var leaveType = _unitOfWork.LeaveTypes.GetById(leaveTypeId);
                balance = new LeaveBalance
                {
                    EmployeeID = employeeId,
                    LeaveTypeID = leaveTypeId,
                    Year = year,
                    TotalEntitlement = leaveType.MaxDaysPerYear,
                    Used = 0,
                    Available = leaveType.MaxDaysPerYear,
                    CreatedAt = DateTime.UtcNow
                };
                _unitOfWork.LeaveBalances.Add(balance);
            }

            balance.Used -= days; // Negative days will decrease used (increase available)
            balance.Available = balance.TotalEntitlement - balance.Used + balance.CarriedForward;
            balance.UpdatedAt = DateTime.UtcNow;

            return _unitOfWork.Complete() > 0;
        }

        private decimal CalculateLeaveDays(DateTime fromDate, DateTime toDate, bool isHalfDay)
        {
            if (isHalfDay)
                return 0.5m;

            var days = (toDate - fromDate).Days + 1;

            // Exclude weekends (simplified - actual calculation would consider holidays too)
            decimal leaveDays = 0;
            for (DateTime date = fromDate; date <= toDate; date = date.AddDays(1))
            {
                if (date.DayOfWeek != DayOfWeek.Saturday && date.DayOfWeek != DayOfWeek.Sunday)
                    leaveDays++;
            }

            return leaveDays;
        }
    }
}
