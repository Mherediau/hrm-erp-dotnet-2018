using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRM.Data.Entities
{
    [Table("PerformanceReviews")]
    public class PerformanceReview
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ReviewID { get; set; }

        [Required]
        public int EmployeeID { get; set; }

        [Required]
        public int ReviewerID { get; set; }

        [Required]
        public int ReviewPeriodID { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime ReviewDate { get; set; }

        [Required]
        public PerformanceRating OverallRating { get; set; }

        [StringLength(2000)]
        public string Strengths { get; set; }

        [StringLength(2000)]
        public string AreasForImprovement { get; set; }

        [StringLength(2000)]
        public string Goals { get; set; }

        [StringLength(2000)]
        public string ReviewerComments { get; set; }

        [StringLength(2000)]
        public string EmployeeComments { get; set; }

        [Required]
        public ReviewStatus Status { get; set; }

        public DateTime? EmployeeAcknowledgedDate { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [ForeignKey("EmployeeID")]
        public virtual Employee Employee { get; set; }

        [ForeignKey("ReviewerID")]
        public virtual Employee Reviewer { get; set; }

        public PerformanceReview()
        {
            CreatedAt = DateTime.UtcNow;
            Status = ReviewStatus.Draft;
        }
    }

    public enum PerformanceRating
    {
        Unsatisfactory = 1,
        NeedsImprovement = 2,
        MeetsExpectations = 3,
        ExceedsExpectations = 4,
        Outstanding = 5
    }

    public enum ReviewStatus
    {
        Draft = 1,
        Submitted = 2,
        Acknowledged = 3,
        Completed = 4
    }

    [Table("TrainingRecords")]
    public class TrainingRecord
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TrainingRecordID { get; set; }

        [Required]
        public int EmployeeID { get; set; }

        [Required]
        public int TrainingCourseID { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime EnrollmentDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? CompletionDate { get; set; }

        [Required]
        public TrainingStatus Status { get; set; }

        public int? Score { get; set; }

        [StringLength(500)]
        public string CertificateUrl { get; set; }

        [StringLength(1000)]
        public string Feedback { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [ForeignKey("EmployeeID")]
        public virtual Employee Employee { get; set; }

        [ForeignKey("TrainingCourseID")]
        public virtual TrainingCourse TrainingCourse { get; set; }

        public TrainingRecord()
        {
            CreatedAt = DateTime.UtcNow;
            Status = TrainingStatus.Enrolled;
        }
    }

    public enum TrainingStatus
    {
        Enrolled = 1,
        InProgress = 2,
        Completed = 3,
        Failed = 4,
        Cancelled = 5
    }

    [Table("TrainingCourses")]
    public class TrainingCourse
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TrainingCourseID { get; set; }

        [Required]
        [StringLength(200)]
        public string CourseName { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [StringLength(100)]
        public string Provider { get; set; }

        public int DurationHours { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal Cost { get; set; }

        public bool IsActive { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        public TrainingCourse()
        {
            CreatedAt = DateTime.UtcNow;
            IsActive = true;
        }
    }

    [Table("EmployeeDocuments")]
    public class EmployeeDocument
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DocumentID { get; set; }

        [Required]
        public int EmployeeID { get; set; }

        [Required]
        [StringLength(100)]
        public string DocumentName { get; set; }

        [Required]
        [StringLength(50)]
        public string DocumentType { get; set; }

        [Required]
        [StringLength(500)]
        public string DocumentUrl { get; set; }

        [Column(TypeName = "date")]
        public DateTime? ExpiryDate { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public DateTime UploadedAt { get; set; }

        public int? UploadedBy { get; set; }

        [ForeignKey("EmployeeID")]
        public virtual Employee Employee { get; set; }

        public EmployeeDocument()
        {
            UploadedAt = DateTime.UtcNow;
        }
    }
}
