using System;
using HRM.Data.Context;
using HRM.Data.Entities;

namespace HRM.Data.Repositories
{
    /// <summary>
    /// Unit of Work pattern implementation for managing transactions.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Employee> Employees { get; }
        IRepository<Department> Departments { get; }
        IRepository<Designation> Designations { get; }
        IRepository<Location> Locations { get; }
        IRepository<Attendance> Attendances { get; }
        IRepository<LeaveApplication> LeaveApplications { get; }
        IRepository<LeaveType> LeaveTypes { get; }
        IRepository<LeaveBalance> LeaveBalances { get; }
        IRepository<PayrollRecord> PayrollRecords { get; }
        IRepository<PayPeriod> PayPeriods { get; }
        IRepository<PerformanceReview> PerformanceReviews { get; }
        IRepository<TrainingRecord> TrainingRecords { get; }
        IRepository<TrainingCourse> TrainingCourses { get; }
        IRepository<EmployeeDocument> EmployeeDocuments { get; }

        int Complete();
    }

    /// <summary>
    /// Unit of Work implementation.
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly HrmDbContext _context;

        public IRepository<Employee> Employees { get; private set; }
        public IRepository<Department> Departments { get; private set; }
        public IRepository<Designation> Designations { get; private set; }
        public IRepository<Location> Locations { get; private set; }
        public IRepository<Attendance> Attendances { get; private set; }
        public IRepository<LeaveApplication> LeaveApplications { get; private set; }
        public IRepository<LeaveType> LeaveTypes { get; private set; }
        public IRepository<LeaveBalance> LeaveBalances { get; private set; }
        public IRepository<PayrollRecord> PayrollRecords { get; private set; }
        public IRepository<PayPeriod> PayPeriods { get; private set; }
        public IRepository<PerformanceReview> PerformanceReviews { get; private set; }
        public IRepository<TrainingRecord> TrainingRecords { get; private set; }
        public IRepository<TrainingCourse> TrainingCourses { get; private set; }
        public IRepository<EmployeeDocument> EmployeeDocuments { get; private set; }

        public UnitOfWork(HrmDbContext context)
        {
            _context = context;

            Employees = new Repository<Employee>(_context);
            Departments = new Repository<Department>(_context);
            Designations = new Repository<Designation>(_context);
            Locations = new Repository<Location>(_context);
            Attendances = new Repository<Attendance>(_context);
            LeaveApplications = new Repository<LeaveApplication>(_context);
            LeaveTypes = new Repository<LeaveType>(_context);
            LeaveBalances = new Repository<LeaveBalance>(_context);
            PayrollRecords = new Repository<PayrollRecord>(_context);
            PayPeriods = new Repository<PayPeriod>(_context);
            PerformanceReviews = new Repository<PerformanceReview>(_context);
            TrainingRecords = new Repository<TrainingRecord>(_context);
            TrainingCourses = new Repository<TrainingCourse>(_context);
            EmployeeDocuments = new Repository<EmployeeDocument>(_context);
        }

        public int Complete()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
