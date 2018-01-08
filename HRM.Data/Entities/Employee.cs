using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRM.Data.Entities
{
    /// <summary>
    /// Represents an employee in the organization.
    /// Contains personal information, employment details, and relationships to other entities.
    /// </summary>
    [Table("Employees")]
    public class Employee
    {
        /// <summary>
        /// Gets or sets the unique identifier for the employee.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int EmployeeID { get; set; }

        /// <summary>
        /// Gets or sets the unique employee code (e.g., EMP-001).
        /// </summary>
        [Required]
        [StringLength(20)]
        [Index("IX_EmployeeCode", IsUnique = true)]
        public string EmployeeCode { get; set; }

        /// <summary>
        /// Gets or sets the employee's first name.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        /// <summary>
        /// Gets or sets the employee's middle name.
        /// </summary>
        [StringLength(50)]
        public string MiddleName { get; set; }

        /// <summary>
        /// Gets or sets the employee's last name.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        /// <summary>
        /// Gets the employee's full name.
        /// </summary>
        [NotMapped]
        public string FullName => $"{FirstName} {MiddleName} {LastName}".Replace("  ", " ").Trim();

        /// <summary>
        /// Gets or sets the employee's email address.
        /// </summary>
        [Required]
        [StringLength(100)]
        [EmailAddress]
        [Index("IX_Email", IsUnique = true)]
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the employee's phone number.
        /// </summary>
        [StringLength(20)]
        [Phone]
        public string Phone { get; set; }

        /// <summary>
        /// Gets or sets the employee's mobile number.
        /// </summary>
        [StringLength(20)]
        [Phone]
        public string Mobile { get; set; }

        /// <summary>
        /// Gets or sets the employee's date of birth.
        /// </summary>
        [Required]
        [Column(TypeName = "date")]
        public DateTime DateOfBirth { get; set; }

        /// <summary>
        /// Gets or sets the employee's gender.
        /// </summary>
        [Required]
        [StringLength(10)]
        public string Gender { get; set; }

        /// <summary>
        /// Gets or sets the employee's marital status.
        /// </summary>
        [StringLength(20)]
        public string MaritalStatus { get; set; }

        /// <summary>
        /// Gets or sets the employee's address line 1.
        /// </summary>
        [StringLength(200)]
        public string AddressLine1 { get; set; }

        /// <summary>
        /// Gets or sets the employee's address line 2.
        /// </summary>
        [StringLength(200)]
        public string AddressLine2 { get; set; }

        /// <summary>
        /// Gets or sets the employee's city.
        /// </summary>
        [StringLength(50)]
        public string City { get; set; }

        /// <summary>
        /// Gets or sets the employee's state/province.
        /// </summary>
        [StringLength(50)]
        public string State { get; set; }

        /// <summary>
        /// Gets or sets the employee's postal code.
        /// </summary>
        [StringLength(10)]
        public string PostalCode { get; set; }

        /// <summary>
        /// Gets or sets the employee's country.
        /// </summary>
        [StringLength(50)]
        public string Country { get; set; }

        /// <summary>
        /// Gets or sets the employee's hire date.
        /// </summary>
        [Required]
        [Column(TypeName = "date")]
        public DateTime HireDate { get; set; }

        /// <summary>
        /// Gets or sets the employee's employment type (Full-time, Part-time, Contract).
        /// </summary>
        [Required]
        public EmploymentType EmploymentType { get; set; }

        /// <summary>
        /// Gets or sets the employee's current status.
        /// </summary>
        [Required]
        public EmployeeStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the department ID this employee belongs to.
        /// </summary>
        [Required]
        public int DepartmentID { get; set; }

        /// <summary>
        /// Gets or sets the designation/job title ID.
        /// </summary>
        [Required]
        public int DesignationID { get; set; }

        /// <summary>
        /// Gets or sets the manager's employee ID (nullable for top-level managers).
        /// </summary>
        public int? ManagerID { get; set; }

        /// <summary>
        /// Gets or sets the location/office ID.
        /// </summary>
        public int? LocationID { get; set; }

        /// <summary>
        /// Gets or sets the employee's termination date (if applicable).
        /// </summary>
        [Column(TypeName = "date")]
        public DateTime? TerminationDate { get; set; }

        /// <summary>
        /// Gets or sets the reason for termination.
        /// </summary>
        [StringLength(500)]
        public string TerminationReason { get; set; }

        /// <summary>
        /// Gets or sets the employee's photo URL.
        /// </summary>
        [StringLength(500)]
        public string PhotoUrl { get; set; }

        /// <summary>
        /// Gets or sets the emergency contact name.
        /// </summary>
        [StringLength(100)]
        public string EmergencyContactName { get; set; }

        /// <summary>
        /// Gets or sets the emergency contact phone number.
        /// </summary>
        [StringLength(20)]
        [Phone]
        public string EmergencyContactPhone { get; set; }

        /// <summary>
        /// Gets or sets the relationship with emergency contact.
        /// </summary>
        [StringLength(50)]
        public string EmergencyContactRelationship { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the record was created.
        /// </summary>
        [Required]
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the user ID who created the record.
        /// </summary>
        public int? CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the record was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        /// <summary>
        /// Gets or sets the user ID who last updated the record.
        /// </summary>
        public int? UpdatedBy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this record is deleted (soft delete).
        /// </summary>
        [Required]
        public bool IsDeleted { get; set; }

        // Navigation properties

        /// <summary>
        /// Gets or sets the department this employee belongs to.
        /// </summary>
        [ForeignKey("DepartmentID")]
        public virtual Department Department { get; set; }

        /// <summary>
        /// Gets or sets the designation/job title of this employee.
        /// </summary>
        [ForeignKey("DesignationID")]
        public virtual Designation Designation { get; set; }

        /// <summary>
        /// Gets or sets the manager of this employee.
        /// </summary>
        [ForeignKey("ManagerID")]
        public virtual Employee Manager { get; set; }

        /// <summary>
        /// Gets or sets the location/office of this employee.
        /// </summary>
        [ForeignKey("LocationID")]
        public virtual Location Location { get; set; }

        /// <summary>
        /// Gets or sets the collection of employees reporting to this employee.
        /// </summary>
        public virtual ICollection<Employee> DirectReports { get; set; }

        /// <summary>
        /// Gets or sets the collection of attendance records for this employee.
        /// </summary>
        public virtual ICollection<Attendance> Attendances { get; set; }

        /// <summary>
        /// Gets or sets the collection of leave applications for this employee.
        /// </summary>
        public virtual ICollection<LeaveApplication> LeaveApplications { get; set; }

        /// <summary>
        /// Gets or sets the collection of payroll records for this employee.
        /// </summary>
        public virtual ICollection<PayrollRecord> PayrollRecords { get; set; }

        /// <summary>
        /// Gets or sets the collection of performance reviews for this employee.
        /// </summary>
        public virtual ICollection<PerformanceReview> PerformanceReviews { get; set; }

        /// <summary>
        /// Gets or sets the collection of training records for this employee.
        /// </summary>
        public virtual ICollection<TrainingRecord> TrainingRecords { get; set; }

        /// <summary>
        /// Gets or sets the collection of documents associated with this employee.
        /// </summary>
        public virtual ICollection<EmployeeDocument> Documents { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Employee"/> class.
        /// </summary>
        public Employee()
        {
            CreatedAt = DateTime.UtcNow;
            Status = EmployeeStatus.Active;
            IsDeleted = false;
            DirectReports = new HashSet<Employee>();
            Attendances = new HashSet<Attendance>();
            LeaveApplications = new HashSet<LeaveApplication>();
            PayrollRecords = new HashSet<PayrollRecord>();
            PerformanceReviews = new HashSet<PerformanceReview>();
            TrainingRecords = new HashSet<TrainingRecord>();
            Documents = new HashSet<EmployeeDocument>();
        }
    }

    /// <summary>
    /// Enumeration for employee status.
    /// </summary>
    public enum EmployeeStatus
    {
        /// <summary>
        /// Employee is currently active.
        /// </summary>
        Active = 1,

        /// <summary>
        /// Employee is on probation.
        /// </summary>
        Probation = 2,

        /// <summary>
        /// Employee is on leave (long-term).
        /// </summary>
        OnLeave = 3,

        /// <summary>
        /// Employee has resigned.
        /// </summary>
        Resigned = 4,

        /// <summary>
        /// Employee has been terminated.
        /// </summary>
        Terminated = 5,

        /// <summary>
        /// Employee has retired.
        /// </summary>
        Retired = 6,

        /// <summary>
        /// Employee is suspended.
        /// </summary>
        Suspended = 7
    }

    /// <summary>
    /// Enumeration for employment type.
    /// </summary>
    public enum EmploymentType
    {
        /// <summary>
        /// Full-time employment.
        /// </summary>
        FullTime = 1,

        /// <summary>
        /// Part-time employment.
        /// </summary>
        PartTime = 2,

        /// <summary>
        /// Contract-based employment.
        /// </summary>
        Contract = 3,

        /// <summary>
        /// Internship.
        /// </summary>
        Intern = 4,

        /// <summary>
        /// Temporary employment.
        /// </summary>
        Temporary = 5,

        /// <summary>
        /// Consultant.
        /// </summary>
        Consultant = 6
    }
}
