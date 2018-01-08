using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRM.Data.Entities
{
    /// <summary>
    /// Represents a leave application submitted by an employee.
    /// </summary>
    [Table("LeaveApplications")]
    public class LeaveApplication
    {
        /// <summary>
        /// Gets or sets the unique identifier for the leave application.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LeaveApplicationID { get; set; }

        /// <summary>
        /// Gets or sets the employee ID who applied for leave.
        /// </summary>
        [Required]
        [Index("IX_Employee_Status", 1)]
        public int EmployeeID { get; set; }

        /// <summary>
        /// Gets or sets the leave type ID.
        /// </summary>
        [Required]
        public int LeaveTypeID { get; set; }

        /// <summary>
        /// Gets or sets the leave start date.
        /// </summary>
        [Required]
        [Column(TypeName = "date")]
        public DateTime FromDate { get; set; }

        /// <summary>
        /// Gets or sets the leave end date.
        /// </summary>
        [Required]
        [Column(TypeName = "date")]
        public DateTime ToDate { get; set; }

        /// <summary>
        /// Gets or sets the number of leave days.
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(5, 2)")]
        public decimal Days { get; set; }

        /// <summary>
        /// Gets or sets the reason for leave.
        /// </summary>
        [Required]
        [StringLength(1000)]
        public string Reason { get; set; }

        /// <summary>
        /// Gets or sets the leave application status.
        /// </summary>
        [Required]
        [Index("IX_Employee_Status", 2)]
        public LeaveStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the manager/approver's employee ID.
        /// </summary>
        public int? ApprovedBy { get; set; }

        /// <summary>
        /// Gets or sets the date when leave was approved/rejected.
        /// </summary>
        public DateTime? ApprovedDate { get; set; }

        /// <summary>
        /// Gets or sets the approver's comments.
        /// </summary>
        [StringLength(500)]
        public string ApproverComments { get; set; }

        /// <summary>
        /// Gets or sets the supporting document URL (e.g., medical certificate).
        /// </summary>
        [StringLength(500)]
        public string DocumentUrl { get; set; }

        /// <summary>
        /// Gets or sets the contact number during leave.
        /// </summary>
        [StringLength(20)]
        [Phone]
        public string ContactDuringLeave { get; set; }

        /// <summary>
        /// Gets or sets the address during leave.
        /// </summary>
        [StringLength(500)]
        public string AddressDuringLeave { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is a half-day leave.
        /// </summary>
        public bool IsHalfDay { get; set; }

        /// <summary>
        /// Gets or sets the half-day session (Morning/Afternoon).
        /// </summary>
        [StringLength(20)]
        public string HalfDaySession { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether leave is compensatory off.
        /// </summary>
        public bool IsCompensatoryOff { get; set; }

        /// <summary>
        /// Gets or sets the date for which compensatory off is claimed.
        /// </summary>
        [Column(TypeName = "date")]
        public DateTime? CompensatoryOffDate { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the application was created.
        /// </summary>
        [Required]
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the application was last updated.
        /// </summary>
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties

        /// <summary>
        /// Gets or sets the employee who applied for this leave.
        /// </summary>
        [ForeignKey("EmployeeID")]
        public virtual Employee Employee { get; set; }

        /// <summary>
        /// Gets or sets the leave type for this application.
        /// </summary>
        [ForeignKey("LeaveTypeID")]
        public virtual LeaveType LeaveType { get; set; }

        /// <summary>
        /// Gets or sets the approver employee.
        /// </summary>
        [ForeignKey("ApprovedBy")]
        public virtual Employee Approver { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="LeaveApplication"/> class.
        /// </summary>
        public LeaveApplication()
        {
            CreatedAt = DateTime.UtcNow;
            Status = LeaveStatus.Pending;
            IsHalfDay = false;
            IsCompensatoryOff = false;
        }
    }

    /// <summary>
    /// Enumeration for leave application status.
    /// </summary>
    public enum LeaveStatus
    {
        /// <summary>
        /// Leave application is pending approval.
        /// </summary>
        Pending = 1,

        /// <summary>
        /// Leave application has been approved.
        /// </summary>
        Approved = 2,

        /// <summary>
        /// Leave application has been rejected.
        /// </summary>
        Rejected = 3,

        /// <summary>
        /// Leave application has been cancelled by employee.
        /// </summary>
        Cancelled = 4,

        /// <summary>
        /// Leave is currently in progress.
        /// </summary>
        InProgress = 5,

        /// <summary>
        /// Leave has been completed.
        /// </summary>
        Completed = 6
    }
}
