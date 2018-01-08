using System;
using System.Collections.Generic;
using System.Linq;
using HRM.Data.Entities;
using HRM.Data.Repositories;

namespace HRM.Business.Services
{
    public interface IPayrollService
    {
        PayrollRecord GetPayrollById(int id);
        IEnumerable<PayrollRecord> GetPayrollByEmployee(int employeeId);
        IEnumerable<PayrollRecord> GetPayrollByPeriod(int payPeriodId);
        PayrollRecord ProcessPayroll(int employeeId, int payPeriodId);
        bool ApprovePayroll(int payrollId, int approvedBy);
        bool DisbursePayroll(int payrollId, string paymentReference);
        IEnumerable<PayPeriod> GetPayPeriods(int year);
        PayPeriod CreatePayPeriod(PayPeriod payPeriod);
        bool ClosePayPeriod(int payPeriodId, int closedBy);
    }

    public class PayrollService : IPayrollService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PayrollService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public PayrollRecord GetPayrollById(int id)
        {
            return _unitOfWork.PayrollRecords.GetById(id);
        }

        public IEnumerable<PayrollRecord> GetPayrollByEmployee(int employeeId)
        {
            return _unitOfWork.PayrollRecords
                .Find(p => p.EmployeeID == employeeId)
                .OrderByDescending(p => p.CreatedAt);
        }

        public IEnumerable<PayrollRecord> GetPayrollByPeriod(int payPeriodId)
        {
            return _unitOfWork.PayrollRecords
                .Find(p => p.PayPeriodID == payPeriodId);
        }

        public PayrollRecord ProcessPayroll(int employeeId, int payPeriodId)
        {
            var employee = _unitOfWork.Employees.GetById(employeeId);
            if (employee == null)
                throw new InvalidOperationException($"Employee {employeeId} not found.");

            var payPeriod = _unitOfWork.PayPeriods.GetById(payPeriodId);
            if (payPeriod == null)
                throw new InvalidOperationException($"Pay period {payPeriodId} not found.");

            if (payPeriod.IsClosed)
                throw new InvalidOperationException("Pay period is closed.");

            // Check if payroll already processed
            var existing = _unitOfWork.PayrollRecords
                .SingleOrDefault(p => p.EmployeeID == employeeId && p.PayPeriodID == payPeriodId);

            if (existing != null)
                throw new InvalidOperationException("Payroll already processed for this employee and period.");

            var payroll = new PayrollRecord
            {
                EmployeeID = employeeId,
                PayPeriodID = payPeriodId,
                BasicSalary = 5000m, // This should come from employee contract/salary structure
                HRA = 1000m,
                TransportAllowance = 500m,
                MedicalAllowance = 500m,
                CreatedAt = DateTime.UtcNow,
                Status = PayrollStatus.Draft
            };

            // Calculate earnings
            payroll.CalculateGrossSalary();

            // Calculate taxes (simplified - actual tax calculation would be more complex)
            payroll.FederalTax = payroll.GrossSalary * 0.15m;
            payroll.StateTax = payroll.GrossSalary * 0.05m;
            payroll.SocialSecurityTax = payroll.GrossSalary * 0.062m;
            payroll.MedicareTax = payroll.GrossSalary * 0.0145m;

            // Calculate other deductions
            payroll.ProvidentFund = payroll.BasicSalary * 0.12m;
            payroll.HealthInsurance = 200m;

            // Calculate net salary
            payroll.CalculateNetSalary();

            _unitOfWork.PayrollRecords.Add(payroll);
            _unitOfWork.Complete();

            return payroll;
        }

        public bool ApprovePayroll(int payrollId, int approvedBy)
        {
            var payroll = _unitOfWork.PayrollRecords.GetById(payrollId);
            if (payroll == null)
                return false;

            payroll.Status = PayrollStatus.Approved;
            payroll.ProcessedDate = DateTime.UtcNow;
            payroll.ProcessedBy = approvedBy;
            payroll.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.PayrollRecords.Update(payroll);
            return _unitOfWork.Complete() > 0;
        }

        public bool DisbursePayroll(int payrollId, string paymentReference)
        {
            var payroll = _unitOfWork.PayrollRecords.GetById(payrollId);
            if (payroll == null)
                return false;

            if (payroll.Status != PayrollStatus.Approved)
                throw new InvalidOperationException("Payroll must be approved before disbursement.");

            payroll.Status = PayrollStatus.Disbursed;
            payroll.DisbursedDate = DateTime.UtcNow;
            payroll.PaymentReference = paymentReference;
            payroll.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.PayrollRecords.Update(payroll);
            return _unitOfWork.Complete() > 0;
        }

        public IEnumerable<PayPeriod> GetPayPeriods(int year)
        {
            return _unitOfWork.PayPeriods
                .Find(p => p.Year == year)
                .OrderBy(p => p.StartDate);
        }

        public PayPeriod CreatePayPeriod(PayPeriod payPeriod)
        {
            if (payPeriod == null)
                throw new ArgumentNullException(nameof(payPeriod));

            payPeriod.CreatedAt = DateTime.UtcNow;
            payPeriod.Status = PayPeriodStatus.Open;

            _unitOfWork.PayPeriods.Add(payPeriod);
            _unitOfWork.Complete();

            return payPeriod;
        }

        public bool ClosePayPeriod(int payPeriodId, int closedBy)
        {
            var payPeriod = _unitOfWork.PayPeriods.GetById(payPeriodId);
            if (payPeriod == null)
                return false;

            // Verify all payroll records are disbursed
            var pendingPayrolls = _unitOfWork.PayrollRecords
                .Find(p => p.PayPeriodID == payPeriodId && p.Status != PayrollStatus.Disbursed)
                .Any();

            if (pendingPayrolls)
                throw new InvalidOperationException("All payroll records must be disbursed before closing the period.");

            payPeriod.Status = PayPeriodStatus.Closed;
            payPeriod.IsClosed = true;
            payPeriod.ClosedDate = DateTime.UtcNow;
            payPeriod.ClosedBy = closedBy;
            payPeriod.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.PayPeriods.Update(payPeriod);
            return _unitOfWork.Complete() > 0;
        }
    }
}
