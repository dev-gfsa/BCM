using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs
{
    public class HrClearanceDto
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }
        [Column("Date_C")]
        [StringLength(10)]
        public string? DateC { get; set; }
        [Column("Emp_ID")]
        public long? EmpId { get; set; }
        [Column("Clearance_Type")]
        public int? ClearanceType { get; set; }
        [Column("Basic_Salary")]
        public long? BasicSalary { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Housing { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Allowances { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Deduction { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? TotalSalary { get; set; }
        [Column("Last_Vacation_Date")]
        [StringLength(10)]
        public string? LastVacationDate { get; set; }
        [Column("Last_Vacation_Type")]
        public int? LastVacationType { get; set; }
        [Column("Vacation_Days_Year")]
        public int? VacationDaysYear { get; set; }
        [Column("Location_ID")]
        public long? LocationId { get; set; }
        [Column("Dep_ID")]
        public long? DepId { get; set; }
        [Column("Bank_ID")]
        [StringLength(10)]
        public string? BankId { get; set; }
        [StringLength(50)]
        public string? Iban { get; set; }
        [Column("Last_Salary_Date")]
        [StringLength(10)]
        public string? LastSalaryDate { get; set; }
        [Column("Vacation_SDate")]
        [StringLength(10)]
        public string? VacationSdate { get; set; }
        [Column("Vacation_EDate")]
        [StringLength(10)]
        public string? VacationEdate { get; set; }
        [Column("Vacation_Account_Day")]
        public int? VacationAccountDay { get; set; }
        [Column("Vacation_Day_WithSalary")]
        public int? VacationDayWithSalary { get; set; }
        [Column("Vacation_Day_WithoutSalary")]
        public int? VacationDayWithoutSalary { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? VacationBalance { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? VacationBalanceAmount { get; set; }
        [Column("Salary_C", TypeName = "decimal(18, 2)")]
        public decimal? SalaryC { get; set; }
        [Column("Housing_C", TypeName = "decimal(18, 2)")]
        public decimal? HousingC { get; set; }
        [Column("Allowance_C", TypeName = "decimal(18, 2)")]
        public decimal? AllowanceC { get; set; }
        [Column("Other_Allowance", TypeName = "decimal(18, 2)")]
        public decimal? OtherAllowance { get; set; }
        [Column("Other_Allowance_Note")]
        public string? OtherAllowanceNote { get; set; }
        [Column("Day_ClearanceAmount", TypeName = "decimal(18, 2)")]
        public decimal? DayClearanceAmount { get; set; }
        [Column("Day_Clearance", TypeName = "decimal(18, 2)")]
        public decimal? DayClearance { get; set; }
        [Column("Tick_Due_Total", TypeName = "decimal(18, 2)")]
        public decimal? TickDueTotal { get; set; }
        [Column("Tick_Due_Cnt")]
        public int? TickDueCnt { get; set; }
        [Column("Tick_Due_Amount", TypeName = "decimal(18, 2)")]
        public decimal? TickDueAmount { get; set; }
        [Column("Total_Allowance", TypeName = "decimal(18, 2)")]
        public decimal? TotalAllowance { get; set; }
        [Column("Ded_Housing", TypeName = "decimal(18, 2)")]
        public decimal? DedHousing { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Loan { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Gosi { get; set; }
        [Column("Gosi_Note")]
        [StringLength(50)]
        public string? GosiNote { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? DedOhad { get; set; }
        [Column("DedOhad_Note")]
        public string? DedOhadNote { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Delay { get; set; }
        [Column("Delay_Cnt")]
        public int? DelayCnt { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Absence { get; set; }
        [Column("Absence_Cnt")]
        public int? AbsenceCnt { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Penalties { get; set; }
        [Column("Total_Deduction", TypeName = "decimal(18, 2)")]
        public decimal? TotalDeduction { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Net { get; set; }
        public string? Note { get; set; }


        [Column("Payroll_ID")]
        public long? PayrollId { get; set; }
        [Column("Count_Day_Work")]
        public int? CountDayWork { get; set; }
        [Column("Vacation_ID")]
        public long? VacationId { get; set; }
        [Column("Last_working_Day")]
        [StringLength(10)]
        public string? LastWorkingDay { get; set; }
        [Column("Other_Deduction", TypeName = "decimal(18, 2)")]
        public decimal? OtherDeduction { get; set; }
        [Column("Other_Deduction_Note")]
        public string? OtherDeductionNote { get; set; }
        [Column("Branch_ID")]
        public long? BranchId { get; set; }
        [Column("Last_Vacation_EDate")]
        [StringLength(10)]
        public string? LastVacationEdate { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class HrClearanceEditDto
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }
        [Column("Date_C")]
        [StringLength(10)]
        public string? DateC { get; set; }
        [Column("Emp_ID")]
        public long? EmpId { get; set; }
        [Column("Clearance_Type")]
        public int? ClearanceType { get; set; }
        [Column("Basic_Salary")]
        public long? BasicSalary { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Housing { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Allowances { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Deduction { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? TotalSalary { get; set; }
        [Column("Last_Vacation_Date")]
        [StringLength(10)]
        public string? LastVacationDate { get; set; }
        [Column("Last_Vacation_Type")]
        public int? LastVacationType { get; set; }
        [Column("Vacation_Days_Year")]
        public int? VacationDaysYear { get; set; }
        [Column("Location_ID")]
        public long? LocationId { get; set; }
        [Column("Dep_ID")]
        public long? DepId { get; set; }
        [Column("Bank_ID")]
        [StringLength(10)]
        public string? BankId { get; set; }
        [StringLength(50)]
        public string? Iban { get; set; }
        [Column("Last_Salary_Date")]
        [StringLength(10)]
        public string? LastSalaryDate { get; set; }
        [Column("Vacation_SDate")]
        [StringLength(10)]
        public string? VacationSdate { get; set; }
        [Column("Vacation_EDate")]
        [StringLength(10)]
        public string? VacationEdate { get; set; }
        [Column("Vacation_Account_Day")]
        public int? VacationAccountDay { get; set; }
        [Column("Vacation_Day_WithSalary")]
        public int? VacationDayWithSalary { get; set; }
        [Column("Vacation_Day_WithoutSalary")]
        public int? VacationDayWithoutSalary { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? VacationBalance { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? VacationBalanceAmount { get; set; }
        [Column("Salary_C", TypeName = "decimal(18, 2)")]
        public decimal? SalaryC { get; set; }
        [Column("Housing_C", TypeName = "decimal(18, 2)")]
        public decimal? HousingC { get; set; }
        [Column("Allowance_C", TypeName = "decimal(18, 2)")]
        public decimal? AllowanceC { get; set; }
        [Column("Other_Allowance", TypeName = "decimal(18, 2)")]
        public decimal? OtherAllowance { get; set; }
        [Column("Other_Allowance_Note")]
        public string? OtherAllowanceNote { get; set; }
        [Column("Day_ClearanceAmount", TypeName = "decimal(18, 2)")]
        public decimal? DayClearanceAmount { get; set; }
        [Column("Day_Clearance", TypeName = "decimal(18, 2)")]
        public decimal? DayClearance { get; set; }
        [Column("Tick_Due_Total", TypeName = "decimal(18, 2)")]
        public decimal? TickDueTotal { get; set; }
        [Column("Tick_Due_Cnt")]
        public int? TickDueCnt { get; set; }
        [Column("Tick_Due_Amount", TypeName = "decimal(18, 2)")]
        public decimal? TickDueAmount { get; set; }
        [Column("Total_Allowance", TypeName = "decimal(18, 2)")]
        public decimal? TotalAllowance { get; set; }
        [Column("Ded_Housing", TypeName = "decimal(18, 2)")]
        public decimal? DedHousing { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Loan { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Gosi { get; set; }
        [Column("Gosi_Note")]
        [StringLength(50)]
        public string? GosiNote { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? DedOhad { get; set; }
        [Column("DedOhad_Note")]
        public string? DedOhadNote { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Delay { get; set; }
        [Column("Delay_Cnt")]
        public int? DelayCnt { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Absence { get; set; }
        [Column("Absence_Cnt")]
        public int? AbsenceCnt { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Penalties { get; set; }
        [Column("Total_Deduction", TypeName = "decimal(18, 2)")]
        public decimal? TotalDeduction { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Net { get; set; }
        public string? Note { get; set; }

        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        [Column("Payroll_ID")]
        public long? PayrollId { get; set; }
        [Column("Count_Day_Work")]
        public int? CountDayWork { get; set; }
        [Column("Vacation_ID")]
        public long? VacationId { get; set; }
        [Column("Last_working_Day")]
        [StringLength(10)]
        public string? LastWorkingDay { get; set; }
        [Column("Other_Deduction", TypeName = "decimal(18, 2)")]
        public decimal? OtherDeduction { get; set; }
        [Column("Other_Deduction_Note")]
        public string? OtherDeductionNote { get; set; }
        [Column("Branch_ID")]
        public long? BranchId { get; set; }
        [Column("Last_Vacation_EDate")]
        [StringLength(10)]
        public string? LastVacationEdate { get; set; }
    }
}
