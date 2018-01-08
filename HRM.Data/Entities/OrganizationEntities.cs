using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRM.Data.Entities
{
    /// <summary>
    /// Represents a department in the organization.
    /// </summary>
    [Table("Departments")]
    public class Department
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DepartmentID { get; set; }

        [Required]
        [StringLength(100)]
        [Index("IX_DepartmentName", IsUnique = true)]
        public string DepartmentName { get; set; }

        [Required]
        [StringLength(20)]
        [Index("IX_DepartmentCode", IsUnique = true)]
        public string DepartmentCode { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public int? ParentDepartmentID { get; set; }

        public int? ManagerID { get; set; }

        public int? LocationID { get; set; }

        public bool IsActive { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        // Navigation properties
        [ForeignKey("ParentDepartmentID")]
        public virtual Department ParentDepartment { get; set; }

        public virtual ICollection<Department> SubDepartments { get; set; }

        [ForeignKey("ManagerID")]
        public virtual Employee Manager { get; set; }

        [ForeignKey("LocationID")]
        public virtual Location Location { get; set; }

        public virtual ICollection<Employee> Employees { get; set; }

        public Department()
        {
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
            SubDepartments = new HashSet<Department>();
            Employees = new HashSet<Employee>();
        }
    }

    [Table("Designations")]
    public class Designation
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DesignationID { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public int Level { get; set; }

        public int? DepartmentID { get; set; }

        public bool IsActive { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        [ForeignKey("DepartmentID")]
        public virtual Department Department { get; set; }

        public virtual ICollection<Employee> Employees { get; set; }

        public Designation()
        {
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
            Employees = new HashSet<Employee>();
        }
    }

    [Table("Locations")]
    public class Location
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LocationID { get; set; }

        [Required]
        [StringLength(100)]
        public string LocationName { get; set; }

        [StringLength(20)]
        public string LocationCode { get; set; }

        [StringLength(200)]
        public string AddressLine1 { get; set; }

        [StringLength(200)]
        public string AddressLine2 { get; set; }

        [StringLength(50)]
        public string City { get; set; }

        [StringLength(50)]
        public string State { get; set; }

        [StringLength(10)]
        public string PostalCode { get; set; }

        [StringLength(50)]
        public string Country { get; set; }

        [StringLength(20)]
        [Phone]
        public string Phone { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        public bool IsHeadOffice { get; set; }

        public bool IsActive { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public virtual ICollection<Employee> Employees { get; set; }
        public virtual ICollection<Department> Departments { get; set; }

        public Location()
        {
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
            IsHeadOffice = false;
            Employees = new HashSet<Employee>();
            Departments = new HashSet<Department>();
        }
    }

    [Table("LeaveTypes")]
    public class LeaveType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LeaveTypeID { get; set; }

        [Required]
        [StringLength(50)]
        public string LeaveTypeName { get; set; }

        [StringLength(20)]
        public string LeaveCode { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public int MaxDaysPerYear { get; set; }

        public bool RequiresApproval { get; set; }

        public bool RequiresDocumentation { get; set; }

        public bool IsPaid { get; set; }

        public bool AllowNegativeBalance { get; set; }

        public bool CarryForward { get; set; }

        public int MaxCarryForwardDays { get; set; }

        public int MinDaysNotice { get; set; }

        public bool IsActive { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public virtual ICollection<LeaveApplication> LeaveApplications { get; set; }
        public virtual ICollection<LeaveBalance> LeaveBalances { get; set; }

        public LeaveType()
        {
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
            RequiresApproval = true;
            IsPaid = true;
            AllowNegativeBalance = false;
            CarryForward = false;
            LeaveApplications = new HashSet<LeaveApplication>();
            LeaveBalances = new HashSet<LeaveBalance>();
        }
    }

    [Table("LeaveBalances")]
    public class LeaveBalance
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LeaveBalanceID { get; set; }

        [Required]
        public int EmployeeID { get; set; }

        [Required]
        public int LeaveTypeID { get; set; }

        [Required]
        public int Year { get; set; }

        [Required]
        [Column(TypeName = "decimal(5, 2)")]
        public decimal TotalEntitlement { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal Used { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal Available { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal CarriedForward { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [ForeignKey("EmployeeID")]
        public virtual Employee Employee { get; set; }

        [ForeignKey("LeaveTypeID")]
        public virtual LeaveType LeaveType { get; set; }

        public LeaveBalance()
        {
            CreatedAt = DateTime.UtcNow;
            Used = 0;
            CarriedForward = 0;
        }
    }

    [Table("Shifts")]
    public class Shift
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ShiftID { get; set; }

        [Required]
        [StringLength(50)]
        public string ShiftName { get; set; }

        [StringLength(20)]
        public string ShiftCode { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        public TimeSpan BreakDuration { get; set; }

        [Column(TypeName = "decimal(5, 2)")]
        public decimal WorkHours { get; set; }

        public int GracePeriodMinutes { get; set; }

        public bool IsNightShift { get; set; }

        public bool IsActive { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public virtual ICollection<Attendance> Attendances { get; set; }

        public Shift()
        {
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
            GracePeriodMinutes = 15;
            Attendances = new HashSet<Attendance>();
        }
    }

    [Table("PayPeriods")]
    public class PayPeriod
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PayPeriodID { get; set; }

        [Required]
        [StringLength(50)]
        public string PeriodName { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime StartDate { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime EndDate { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime PaymentDate { get; set; }

        [Required]
        public PayPeriodStatus Status { get; set; }

        public int Year { get; set; }

        public int Month { get; set; }

        public bool IsClosed { get; set; }

        public DateTime? ClosedDate { get; set; }

        public int? ClosedBy { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public int? CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public int? UpdatedBy { get; set; }

        public virtual ICollection<PayrollRecord> PayrollRecords { get; set; }

        public PayPeriod()
        {
            CreatedAt = DateTime.UtcNow;
            Status = PayPeriodStatus.Open;
            IsClosed = false;
            PayrollRecords = new HashSet<PayrollRecord>();
        }
    }

    public enum PayPeriodStatus
    {
        Open = 1,
        Processing = 2,
        Closed = 3
    }

    [Table("PayrollComponents")]
    public class PayrollComponent
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ComponentID { get; set; }

        [Required]
        public int PayrollID { get; set; }

        [Required]
        [StringLength(50)]
        public string ComponentName { get; set; }

        [Required]
        public ComponentType ComponentType { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Amount { get; set; }

        [StringLength(200)]
        public string Description { get; set; }

        [ForeignKey("PayrollID")]
        public virtual PayrollRecord PayrollRecord { get; set; }
    }

    public enum ComponentType
    {
        Earning = 1,
        Deduction = 2,
        Tax = 3
    }
}
