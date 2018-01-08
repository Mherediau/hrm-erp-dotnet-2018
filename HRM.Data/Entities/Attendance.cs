using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRM.Data.Entities
{
    /// <summary>
    /// Represents a daily attendance record for an employee.
    /// </summary>
    [Table("Attendance")]
    public class Attendance
    {
        /// <summary>
        /// Gets or sets the unique identifier for the attendance record.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AttendanceID { get; set; }

        /// <summary>
        /// Gets or sets the employee ID for this attendance record.
        /// </summary>
        [Required]
        public int EmployeeID { get; set; }

        /// <summary>
        /// Gets or sets the date of this attendance record.
        /// </summary>
        [Required]
        [Column(TypeName = "date")]
        [Index("IX_Employee_Date", 2)]
        public DateTime Date { get; set; }

        /// <summary>
        /// Gets or sets the check-in time.
        /// </summary>
        public DateTime? CheckIn { get; set; }

        /// <summary>
        /// Gets or sets the check-out time.
        /// </summary>
        public DateTime? CheckOut { get; set; }

        /// <summary>
        /// Gets or sets the total work hours for the day.
        /// </summary>
        [Column(TypeName = "decimal(5, 2)")]
        public decimal WorkHours { get; set; }

        /// <summary>
        /// Gets or sets the overtime hours.
        /// </summary>
        [Column(TypeName = "decimal(5, 2)")]
        public decimal OvertimeHours { get; set; }

        /// <summary>
        /// Gets or sets the break hours.
        /// </summary>
        [Column(TypeName = "decimal(5, 2)")]
        public decimal BreakHours { get; set; }

        /// <summary>
        /// Gets or sets the attendance status.
        /// </summary>
        [Required]
        public AttendanceStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the shift ID for this attendance.
        /// </summary>
        public int? ShiftID { get; set; }

        /// <summary>
        /// Gets or sets remarks or notes for this attendance.
        /// </summary>
        [StringLength(500)]
        public string Remarks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this is a manual entry.
        /// </summary>
        public bool IsManualEntry { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether late arrival.
        /// </summary>
        public bool IsLate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether early departure.
        /// </summary>
        public bool IsEarlyDeparture { get; set; }

        /// <summary>
        /// Gets or sets the late arrival minutes.
        /// </summary>
        public int LateMinutes { get; set; }

        /// <summary>
        /// Gets or sets the biometric device ID used for check-in.
        /// </summary>
        [StringLength(50)]
        public string BiometricDeviceID { get; set; }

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

        // Navigation properties

        /// <summary>
        /// Gets or sets the employee associated with this attendance record.
        /// </summary>
        [ForeignKey("EmployeeID")]
        [Index("IX_Employee_Date", 1)]
        public virtual Employee Employee { get; set; }

        /// <summary>
        /// Gets or sets the shift associated with this attendance record.
        /// </summary>
        [ForeignKey("ShiftID")]
        public virtual Shift Shift { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Attendance"/> class.
        /// </summary>
        public Attendance()
        {
            CreatedAt = DateTime.UtcNow;
            Status = AttendanceStatus.Present;
            IsManualEntry = false;
            IsLate = false;
            IsEarlyDeparture = false;
        }
    }

    /// <summary>
    /// Enumeration for attendance status.
    /// </summary>
    public enum AttendanceStatus
    {
        /// <summary>
        /// Employee was present.
        /// </summary>
        Present = 1,

        /// <summary>
        /// Employee was absent.
        /// </summary>
        Absent = 2,

        /// <summary>
        /// Employee was on leave.
        /// </summary>
        OnLeave = 3,

        /// <summary>
        /// Employee was on holiday.
        /// </summary>
        Holiday = 4,

        /// <summary>
        /// Weekend/off day.
        /// </summary>
        WeekOff = 5,

        /// <summary>
        /// Employee worked from home.
        /// </summary>
        WorkFromHome = 6,

        /// <summary>
        /// Employee was on business trip.
        /// </summary>
        BusinessTrip = 7,

        /// <summary>
        /// Half day present.
        /// </summary>
        HalfDay = 8,

        /// <summary>
        /// Pending regularization.
        /// </summary>
        Pending = 9
    }
}
