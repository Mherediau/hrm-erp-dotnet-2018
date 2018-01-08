using System.Data.Entity;
using HRM.Data.Entities;

namespace HRM.Data.Context
{
    /// <summary>
    /// Entity Framework DbContext for the HRM system.
    /// Manages all entity sets and database configuration.
    /// </summary>
    public class HrmDbContext : DbContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="HrmDbContext"/> class.
        /// </summary>
        public HrmDbContext() : base("name=HrmConnection")
        {
            Configuration.LazyLoadingEnabled = true;
            Configuration.ProxyCreationEnabled = true;
        }

        // Employee Management
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Department> Departments { get; set; }
        public virtual DbSet<Designation> Designations { get; set; }
        public virtual DbSet<Location> Locations { get; set; }
        public virtual DbSet<EmployeeDocument> EmployeeDocuments { get; set; }

        // Attendance Management
        public virtual DbSet<Attendance> Attendances { get; set; }
        public virtual DbSet<Shift> Shifts { get; set; }

        // Leave Management
        public virtual DbSet<LeaveApplication> LeaveApplications { get; set; }
        public virtual DbSet<LeaveType> LeaveTypes { get; set; }
        public virtual DbSet<LeaveBalance> LeaveBalances { get; set; }

        // Payroll Management
        public virtual DbSet<PayrollRecord> PayrollRecords { get; set; }
        public virtual DbSet<PayPeriod> PayPeriods { get; set; }
        public virtual DbSet<PayrollComponent> PayrollComponents { get; set; }

        // Performance Management
        public virtual DbSet<PerformanceReview> PerformanceReviews { get; set; }

        // Training Management
        public virtual DbSet<TrainingRecord> TrainingRecords { get; set; }
        public virtual DbSet<TrainingCourse> TrainingCourses { get; set; }

        /// <summary>
        /// Configures the model that was discovered by convention from the entity types.
        /// </summary>
        /// <param name="modelBuilder">The builder being used to construct the model for this context.</param>
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Employee self-referencing relationship (Manager -> Direct Reports)
            modelBuilder.Entity<Employee>()
                .HasOptional(e => e.Manager)
                .WithMany(e => e.DirectReports)
                .HasForeignKey(e => e.ManagerID)
                .WillCascadeOnDelete(false);

            // Configure Department self-referencing relationship
            modelBuilder.Entity<Department>()
                .HasOptional(d => d.ParentDepartment)
                .WithMany(d => d.SubDepartments)
                .HasForeignKey(d => d.ParentDepartmentID)
                .WillCascadeOnDelete(false);

            // Configure Department -> Manager relationship
            modelBuilder.Entity<Department>()
                .HasOptional(d => d.Manager)
                .WithMany()
                .HasForeignKey(d => d.ManagerID)
                .WillCascadeOnDelete(false);

            // Configure LeaveApplication -> Employee relationship
            modelBuilder.Entity<LeaveApplication>()
                .HasRequired(l => l.Employee)
                .WithMany(e => e.LeaveApplications)
                .HasForeignKey(l => l.EmployeeID)
                .WillCascadeOnDelete(false);

            // Configure LeaveApplication -> Approver relationship
            modelBuilder.Entity<LeaveApplication>()
                .HasOptional(l => l.Approver)
                .WithMany()
                .HasForeignKey(l => l.ApprovedBy)
                .WillCascadeOnDelete(false);

            // Configure PerformanceReview -> Employee relationship
            modelBuilder.Entity<PerformanceReview>()
                .HasRequired(p => p.Employee)
                .WithMany(e => e.PerformanceReviews)
                .HasForeignKey(p => p.EmployeeID)
                .WillCascadeOnDelete(false);

            // Configure PerformanceReview -> Reviewer relationship
            modelBuilder.Entity<PerformanceReview>()
                .HasRequired(p => p.Reviewer)
                .WithMany()
                .HasForeignKey(p => p.ReviewerID)
                .WillCascadeOnDelete(false);

            // Configure decimal precision for all decimal properties
            modelBuilder.Properties<decimal>()
                .Configure(config => config.HasPrecision(18, 2));

            // Configure string length defaults
            modelBuilder.Properties<string>()
                .Configure(config => config.HasMaxLength(255));
        }

        /// <summary>
        /// Creates a new instance of an entity context that can be used to save multiple entity types.
        /// </summary>
        /// <returns>A new DbContext instance.</returns>
        public static HrmDbContext Create()
        {
            return new HrmDbContext();
        }
    }
}
