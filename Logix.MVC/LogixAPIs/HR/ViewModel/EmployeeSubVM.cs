using Logix.Application.Validators;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.HR;
using Microsoft.EntityFrameworkCore;

namespace Logix.MVC.LogixAPIs.HR.ViewModel
{
   //  للبحث ونتائج البحث
    public class EmployeeSubFilterDto
    {
        public int? BranchId { get; set; }
        public string? EmpId { get; set; }
        public long Id { get; set; }
        public string? EmpName { get; set; }
        public string? EmpName2 { get; set; }
        public int? JobType { get; set; }
        public int? JobCatagoriesId { get; set; }
        public int? DeptId { get; set; }
        public int? DrpjobTypeId { get; set; }
        public int? StatusId { get; set; }
        public int? NationalityId { get; set; }
        public int? LocationId { get; set; }
        public string? PassportNo { get; set; }
        public string? IdNo { get; set; }
        public string? EntryNo { get; set; }
        public int? SponsorsId { get; set; }
        public int? FacilityId { get; set; }
        public string? BraName { get; set; }
        public string? DepName { get; set; }
        public string? LocName { get; set; }
        public string? CatName { get; set; }
        public string? EmpStatusName { get; set; }

        public long? ManagerId { get; set; }
        public long? Manager2Id { get; set; }
        public long? Manager3Id { get; set; }
        public string? ManagerName { get; set; }
        public string? Manager2Name { get; set; }
        public string? Manager3Name { get; set; }
    }
    public class EmpManagerIdChangedVM
    {
        public string? EmpId { get; set; }
        public string? EmpName { get; set; }

    }
    public class EmpIdChangedVM
    {
        public string? EmpId { get; set; }
        public string? EmpName { get; set; }
        public string? EmpName2 { get; set; }
        public string? IdNo { get; set; }
        public int? BankId { get; set; }
        public string? Iban { get; set; }
        public int? NationalityId { get; set; }
        public int? BranchId { get; set; }
        public int? Gender { get; set; }



    }

    //public class DirectJobEmpIdChangedVM
    //{
    //    public string? EmpName { get; set; }

    //    public long VacationId { get; set; }
    //    [Column("Vacation_Type_Name")]
    //    [StringLength(500)]
    //    public string? VacationTypeName { get; set; }
    //    [Column("Emp_name")]
    //    [StringLength(250)]
    //    public string? EmpName { get; set; }
    //    [Column("BRANCH_ID")]
    //    public int? BranchId { get; set; }
    //    [Column("Vacation_SDate")]
    //    [StringLength(10)]
    //    [Unicode(false)]
    //    public string? VacationSdate { get; set; }
    //    [Column("Vacation_Account_Day")]
    //    public int? VacationAccountDay { get; set; }
    //    [Column("Vacation_EDate")]
    //    [StringLength(10)]
    //    [Unicode(false)]
    //    public string? VacationEdate { get; set; }
    //    [Column("Vacation_Type_Id")]
    //    public int? VacationTypeId { get; set; }
    //    [StringLength(4000)]
    //    public string? Note { get; set; }
    //    public bool? IsDeleted { get; set; }
    //    [Column(TypeName = "datetime")]
    //    public DateTime? ModifiedOn { get; set; }
    //    public long? ModifiedBy { get; set; }
    //    [Column(TypeName = "datetime")]
    //    public DateTime? CreatedOn { get; set; }
    //    public long? CreatedBy { get; set; }
    //    public bool? Approve { get; set; }
    //    public int? FinancelYear { get; set; }
    //    [Column("Decision_Date")]
    //    [StringLength(10)]
    //    [Unicode(false)]
    //    public string? DecisionDate { get; set; }
    //    [Column("Decision_No")]
    //    [StringLength(50)]
    //    public string? DecisionNo { get; set; }
    //    [Column("HR_VDT_Id")]
    //    public int? HrVdtId { get; set; }
    //    [Column("Vacation_RDate")]
    //    [StringLength(10)]
    //    [Unicode(false)]
    //    public string? VacationRdate { get; set; }
    //    [Column("Emp_ID")]
    //    public long? EmpId { get; set; }
    //    public bool? IsSalary { get; set; }
    //    [Column("Status_Name")]
    //    [StringLength(50)]
    //    public string? StatusName { get; set; }
    //    [Column("Emp_Code")]
    //    [StringLength(50)]
    //    public string EmpCode { get; set; } = null!;
    //    [Column("Dept_ID")]
    //    public int? DeptId { get; set; }
    //    public int? Location { get; set; }
    //    [Column("Deducted_Balance_Vacation")]
    //    public bool? DeductedBalanceVacation { get; set; }
    //    [Column("Weekend_Include")]
    //    public bool? WeekendInclude { get; set; }
    //    [Column("Deducted_Service_Period")]
    //    public bool? DeductedServicePeriod { get; set; }
    //    [Column("Vacation_Type_Name2")]
    //    [StringLength(500)]
    //    public string? VacationTypeName2 { get; set; }
    //    [Column("Dep_Name")]
    //    [StringLength(200)]
    //    public string? DepName { get; set; }
    //    [Column("Location_Name")]
    //    [StringLength(200)]
    //    public string? LocationName { get; set; }
    //    [Column("Cat_ID")]
    //    public int? CatId { get; set; }
    //    public bool? NeedJoinRequest { get; set; }
    //    [Column("Status_Id")]
    //    public int? StatusId { get; set; }
    //    [Column("Dep_Name2")]
    //    [StringLength(200)]
    //    public string? DepName2 { get; set; }
    //    [Column("Location_Name2")]
    //    [StringLength(200)]
    //    public string? LocationName2 { get; set; }
    //    [Column("Status_Name2")]
    //    [StringLength(250)]
    //    public string? StatusName2 { get; set; }
    //    [Column("Facility_Name2")]
    //    [StringLength(500)]
    //    public string? FacilityName2 { get; set; }
    //    [Column("Qualification_Name2")]
    //    [StringLength(250)]
    //    public string? QualificationName2 { get; set; }
    //    [Column("Cat_name2")]
    //    [StringLength(250)]
    //    public string? CatName2 { get; set; }
    //    [Column("Nationality_Name2")]
    //    [StringLength(250)]
    //    public string? NationalityName2 { get; set; }
    //    [Column("Emp_name2")]
    //    [StringLength(250)]
    //    public string? EmpName2 { get; set; }
    //    [Column("BRA_NAME")]
    //    public string? BraName { get; set; }
    //    [Column("BRA_NAME2")]
    //    public string? BraName2 { get; set; }
    //    [Column("Location_ID")]
    //    public int? LocationId { get; set; }
    //    [Column("Shift_ID")]
    //    public int? ShiftId { get; set; }
    //    [Column("TimeTable_ID")]
    //    public int? TimeTableId { get; set; }
    //    [Column(TypeName = "decimal(18, 2)")]
    //    public decimal? Salary { get; set; }
        

    //}
}
