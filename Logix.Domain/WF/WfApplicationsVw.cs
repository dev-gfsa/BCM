using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.WF
{
    [Keyless]
    public partial class WfApplicationsVw
    {
        [Column("Application_Type_Name")]
        [StringLength(250)]
        public string? ApplicationTypeName { get; set; }
        [Column("Applicants_Name")]
        [StringLength(250)]
        public string? ApplicantsName { get; set; }
        [Column("ID")]
        public long Id { get; set; }
        [Column("Applicants_ID")]
        public long? ApplicantsId { get; set; }
        [Column("Application_Date")]
        [StringLength(10)]
        public string? ApplicationDate { get; set; }
        [Column("Applications_Type_ID")]
        public int? ApplicationsTypeId { get; set; }
        [Column("Status_ID")]
        public int? StatusId { get; set; }
        [Column("Step_ID")]
        public int? StepId { get; set; }
        public string? Note { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        [Column("Step_Name")]
        [StringLength(250)]
        public string? StepName { get; set; }
        [Column("Status_Name")]
        [StringLength(50)]
        public string? StatusName { get; set; }
        [Column("Application_Code")]
        public long? ApplicationCode { get; set; }
        [Column("URL")]
        public string? Url { get; set; }
        public bool? IsCouncil { get; set; }
        [Column("Allow_Attach")]
        public bool? AllowAttach { get; set; }
        public bool? SendOnly { get; set; }
        [Column("ISDecision")]
        public bool? Isdecision { get; set; }
        [Column("Emp_name")]
        [StringLength(250)]
        public string? EmpName { get; set; }
        [Column("ID_No")]
        [StringLength(50)]
        public string? IdNo { get; set; }
        [Column("Emp_ID")]
        [StringLength(50)]
        public string? EmpId { get; set; }
        [Column("Emp_name2")]
        [StringLength(250)]
        public string? EmpName2 { get; set; }
        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Salary { get; set; }
        [Column("Dep_Name")]
        [StringLength(200)]
        public string? DepName { get; set; }
        [Column("Nationality_Name")]
        [StringLength(250)]
        public string? NationalityName { get; set; }
        [Column("DOAppointment")]
        [StringLength(12)]
        public string? Doappointment { get; set; }
        [Column("Cat_name")]
        [StringLength(250)]
        public string? CatName { get; set; }
        public int? Location { get; set; }
        [Column("Dept_ID")]
        public int? DeptId { get; set; }
        [Column("Location_Name")]
        [StringLength(200)]
        public string? LocationName { get; set; }
        [Column("Chk_Dep_ID")]
        public bool? ChkDepId { get; set; }
        [Column("Chk_Location_ID")]
        public bool? ChkLocationId { get; set; }
        [Column("Job_Type")]
        public int? JobType { get; set; }
        [Column("Dep_Parent_ID")]
        public long? DepParentId { get; set; }
        [Column("Step_Type_ID")]
        public int? StepTypeId { get; set; }
        [StringLength(50)]
        public string? Email { get; set; }
        [Column("Dep_Parent_Parent_ID")]
        public long? DepParentParentId { get; set; }
        [Column("Manager_ID")]
        public long? ManagerId { get; set; }
        [Column("Chk_Manager_ID")]
        public bool? ChkManagerId { get; set; }
        [Column("Chk_Emp_ID")]
        public bool? ChkEmpId { get; set; }
        [Column("Dep_Manger_ID")]
        public long? DepMangerId { get; set; }
        [Column("Dep_Parent_Manger_ID")]
        public long? DepParentMangerId { get; set; }
        [Column("Manager3_ID")]
        public long? Manager3Id { get; set; }
        [Column("Manager2_ID")]
        public long? Manager2Id { get; set; }
        [Column("Application_Type_Name2")]
        [StringLength(250)]
        public string? ApplicationTypeName2 { get; set; }
        [Column("Status_Name2")]
        [StringLength(50)]
        public string? StatusName2 { get; set; }
        [Column("Alternative_Emp_ID")]
        public long? AlternativeEmpId { get; set; }
        public string? Latitude { get; set; }
        [Column("Des_Date")]
        [StringLength(10)]
        public string? DesDate { get; set; }
        [Column("Des_No")]
        [StringLength(50)]
        public string? DesNo { get; set; }
        [Column("longitude")]
        public string? Longitude { get; set; }
        [Column("Level_No")]
        public int? LevelNo { get; set; }
        [Column("Step_Name2")]
        [StringLength(250)]
        public string? StepName2 { get; set; }
        [Column("Chk_Alternative_Emp_ID")]
        public bool? ChkAlternativeEmpId { get; set; }
        [Column("Branch_ID")]
        public long? BranchId { get; set; }
        [Column("Branch_Name")]
        public string? BranchName { get; set; }
        [Column("ModifiedBy_Name")]
        [StringLength(50)]
        public string? ModifiedByName { get; set; }
        [Column("Branch_Name2")]
        public string? BranchName2 { get; set; }
        [StringLength(57)]
        public string? Duration { get; set; }
        [Column("Location_Manger_ID")]
        public long? LocationMangerId { get; set; }
        [Column("Not_Allow_Repeat_Request")]
        public bool? NotAllowRepeatRequest { get; set; }
        [Column("Due_Date", TypeName = "datetime")]
        public DateTime? DueDate { get; set; }
        [Column("Customer_ID")]
        public long? CustomerId { get; set; }
        [Column("Project_ID")]
        public int? ProjectId { get; set; }
        [Column("Project_Item_ID")]
        public int? ProjectItemId { get; set; }
        [Column("System_ID")]
        public long? SystemId { get; set; }
        [Column("Group_Name")]
        [StringLength(2500)]
        public string? GroupName { get; set; }
        [Column("Group_Name2")]
        [StringLength(2500)]
        public string? GroupName2 { get; set; }
        [Column("Project_Name")]
        [StringLength(2500)]
        public string? ProjectName { get; set; }
        [Column("Project_Item_Name")]
        public string? ProjectItemName { get; set; }
        [Column("Customer_Name")]
        [StringLength(2500)]
        public string? CustomerName { get; set; }
        [Column("USER_FULLNAME")]
        [StringLength(50)]
        public string? UserFullname { get; set; }
        [Column("Customer_Code")]
        [StringLength(250)]
        public string? CustomerCode { get; set; }
        [Column("Chk_Dep_Manager_ID")]
        public bool? ChkDepManagerId { get; set; }
        [Column("Chk_Location_Manager_ID")]
        public bool? ChkLocationManagerId { get; set; }
        [Column("Chk_Manager1_ID")]
        public bool? ChkManager1Id { get; set; }
        [Column("Chk_Manager2_ID")]
        public bool? ChkManager2Id { get; set; }
        [Column("Chk_Project_Manager_ID")]
        public bool? ChkProjectManagerId { get; set; }
        [Column("Chk_Customer_ID")]
        public bool? ChkCustomerId { get; set; }
        [Column("Project_Manager_ID")]
        public long? ProjectManagerId { get; set; }
        [Column("Sys_Group_Query")]
        public string? SysGroupQuery { get; set; }
        [Column("Dep_Name2")]
        [StringLength(200)]
        public string? DepName2 { get; set; }
        [Column("Location_Name2")]
        [StringLength(200)]
        public string? LocationName2 { get; set; }
        public long? AuthorizedSignatory { get; set; }
        [Column("Decisions_Type")]
        public long? DecisionsType { get; set; }
        [Column("Chk_SignDecision")]
        public bool? ChkSignDecision { get; set; }
        [Column("Chk_Facility")]
        public bool? ChkFacility { get; set; }
        [Column("Chk_Branch")]
        public bool? ChkBranch { get; set; }
        [Column("Chk_Branchs")]
        public bool? ChkBranchs { get; set; }
        [StringLength(1000)]
        public string? Subject { get; set; }
        [Column("Facility_ID")]
        public long? FacilityId { get; set; }
    }
}
