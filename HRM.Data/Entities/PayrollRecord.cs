using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HRM.Data.Entities
{
    /// <summary>
    /// Represents a payroll record for an employee for a specific pay period.
    /// </summary>
    [Table("PayrollRecords")]
    public class PayrollRecord
    {
        /// <summary>
        /// Gets or sets the unique identifier for the payroll record.
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int PayrollID { get; set; }

        /// <summary>
        /// Gets or sets the employee ID for this payroll record.
        /// </summary>
        [Required]
        [Index("IX_Employee_PayPeriod", 1)]
        public int EmployeeID { get; set; }

        /// <summary>
        /// Gets or sets the pay period ID.
        /// </summary>
        [Required]
        [Index("IX_Employee_PayPeriod", 2)]
        public int PayPeriodID { get; set; }

        /// <summary>
        /// Gets or sets the basic salary for this pay period.
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal BasicSalary { get; set; }

        /// <summary>
        /// Gets or sets the house rent allowance.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal HRA { get; set; }

        /// <summary>
        /// Gets or sets the transport allowance.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TransportAllowance { get; set; }

        /// <summary>
        /// Gets or sets the medical allowance.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal MedicalAllowance { get; set; }

        /// <summary>
        /// Gets or sets the special allowance.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal SpecialAllowance { get; set; }

        /// <summary>
        /// Gets or sets other allowances.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal OtherAllowances { get; set; }

        /// <summary>
        /// Gets or sets the overtime payment.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal OvertimePay { get; set; }

        /// <summary>
        /// Gets or sets the bonus amount.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Bonus { get; set; }

        /// <summary>
        /// Gets or sets the commission amount.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Commission { get; set; }

        /// <summary>
        /// Gets or sets the gross salary (total earnings before deductions).
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal GrossSalary { get; set; }

        /// <summary>
        /// Gets or sets the federal income tax deduction.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal FederalTax { get; set; }

        /// <summary>
        /// Gets or sets the state income tax deduction.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal StateTax { get; set; }

        /// <summary>
        /// Gets or sets the local income tax deduction.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal LocalTax { get; set; }

        /// <summary>
        /// Gets or sets the Social Security tax deduction.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal SocialSecurityTax { get; set; }

        /// <summary>
        /// Gets or sets the Medicare tax deduction.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal MedicareTax { get; set; }

        /// <summary>
        /// Gets or sets the provident fund deduction.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal ProvidentFund { get; set; }

        /// <summary>
        /// Gets or sets the health insurance deduction.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal HealthInsurance { get; set; }

        /// <summary>
        /// Gets or sets the loan deduction.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal LoanDeduction { get; set; }

        /// <summary>
        /// Gets or sets other deductions.
        /// </summary>
        [Column(TypeName = "decimal(18, 2)")]
        public decimal OtherDeductions { get; set; }

        /// <summary>
        /// Gets or sets the total tax deductions.
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalTaxDeductions { get; set; }

        /// <summary>
        /// Gets or sets the total other deductions.
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal TotalOtherDeductions { get; set; }

        /// <summary>
        /// Gets or sets the net salary (take-home pay after all deductions).
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal NetSalary { get; set; }

        /// <summary>
        /// Gets or sets the payroll status.
        /// </summary>
        [Required]
        [Index("IX_Status")]
        public PayrollStatus Status { get; set; }

        /// <summary>
        /// Gets or sets the payment method.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string PaymentMethod { get; set; }

        /// <summary>
        /// Gets or sets the bank account number for direct deposit.
        /// </summary>
        [StringLength(50)]
        public string BankAccountNumber { get; set; }

        /// <summary>
        /// Gets or sets the payment reference/transaction ID.
        /// </summary>
        [StringLength(100)]
        public string PaymentReference { get; set; }

        /// <summary>
        /// Gets or sets the date when payroll was processed.
        /// </summary>
        public DateTime? ProcessedDate { get; set; }

        /// <summary>
        /// Gets or sets the user ID who processed the payroll.
        /// </summary>
        public int? ProcessedBy { get; set; }

        /// <summary>
        /// Gets or sets the date when payment was disbursed.
        /// </summary>
        public DateTime? DisbursedDate { get; set; }

        /// <summary>
        /// Gets or sets the payslip PDF URL.
        /// </summary>
        [StringLength(500)]
        public string PayslipUrl { get; set; }

        /// <summary>
        /// Gets or sets remarks or notes for this payroll record.
        /// </summary>
        [StringLength(1000)]
        public string Remarks { get; set; }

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
        /// Gets or sets the employee associated with this payroll record.
        /// </summary>
        [ForeignKey("EmployeeID")]
        public virtual Employee Employee { get; set; }

        /// <summary>
        /// Gets or sets the pay period for this payroll record.
        /// </summary>
        [ForeignKey("PayPeriodID")]
        public virtual PayPeriod PayPeriod { get; set; }

        /// <summary>
        /// Gets or sets the collection of detailed payroll components.
        /// </summary>
        public virtual ICollection<PayrollComponent> Components { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="PayrollRecord"/> class.
        /// </summary>
        public PayrollRecord()
        {
            CreatedAt = DateTime.UtcNow;
            Status = PayrollStatus.Draft;
            PaymentMethod = "Bank Transfer";
            Components = new HashSet<PayrollComponent>();
        }

        /// <summary>
        /// Calculates the gross salary from all earnings.
        /// </summary>
        public void CalculateGrossSalary()
        {
            GrossSalary = BasicSalary + HRA + TransportAllowance + MedicalAllowance +
                          SpecialAllowance + OtherAllowances + OvertimePay + Bonus + Commission;
        }

        /// <summary>
        /// Calculates the total tax deductions.
        /// </summary>
        public void CalculateTotalTaxDeductions()
        {
            TotalTaxDeductions = FederalTax + StateTax + LocalTax + SocialSecurityTax + MedicareTax;
        }

        /// <summary>
        /// Calculates the total other deductions.
        /// </summary>
        public void CalculateTotalOtherDeductions()
        {
            TotalOtherDeductions = ProvidentFund + HealthInsurance + LoanDeduction + OtherDeductions;
        }

        /// <summary>
        /// Calculates the net salary after all deductions.
        /// </summary>
        public void CalculateNetSalary()
        {
            CalculateGrossSalary();
            CalculateTotalTaxDeductions();
            CalculateTotalOtherDeductions();
            NetSalary = GrossSalary - TotalTaxDeductions - TotalOtherDeductions;
        }
    }

    /// <summary>
    /// Enumeration for payroll status.
    /// </summary>
    public enum PayrollStatus
    {
        /// <summary>
        /// Payroll is in draft status.
        /// </summary>
        Draft = 1,

        /// <summary>
        /// Payroll is pending approval.
        /// </summary>
        PendingApproval = 2,

        /// <summary>
        /// Payroll has been approved.
        /// </summary>
        Approved = 3,

        /// <summary>
        /// Payroll has been processed.
        /// </summary>
        Processed = 4,

        /// <summary>
        /// Payment has been disbursed.
        /// </summary>
        Disbursed = 5,

        /// <summary>
        /// Payroll has been rejected.
        /// </summary>
        Rejected = 6,

        /// <summary>
        /// Payroll has been cancelled.
        /// </summary>
        Cancelled = 7
    }
}
