using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.WF
{
    [Keyless]
    public partial class WfApplicationsStatusVw
    {
        [Column("Status_Name")]
        [StringLength(50)]
        public string? StatusName { get; set; }
        [Column("Step_Name")]
        [StringLength(50)]
        public string? StepName { get; set; }
        [Column("USER_FULLNAME")]
        [StringLength(50)]
        public string? UserFullname { get; set; }
        [Column("ID")]
        public long Id { get; set; }
        [Column("Applications_ID")]
        public long? ApplicationsId { get; set; }
        [Column("Applicants_ID")]
        public long? ApplicantsId { get; set; }
        [Column("Status_ID")]
        public int? StatusId { get; set; }
        [Column("New_Status_ID")]
        public int? NewStatusId { get; set; }
        [Column("Step_ID")]
        public int? StepId { get; set; }
        public string? Note { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        [Column("Old_Step_ID")]
        public int? OldStepId { get; set; }
        [Column("Council_No")]
        [StringLength(50)]
        public string? CouncilNo { get; set; }
        [Column("Council_Date")]
        [StringLength(10)]
        public string? CouncilDate { get; set; }
        public bool IsCouncil { get; set; }
        [StringLength(50)]
        public string? DesNo { get; set; }
        [Column("USER_EMAIL")]
        [StringLength(50)]
        public string? UserEmail { get; set; }
        [Column("Emp_name2")]
        [StringLength(250)]
        public string? EmpName2 { get; set; }
        [Column("Step_Name2")]
        [StringLength(50)]
        public string? StepName2 { get; set; }
        [Column("Status_Name2")]
        [StringLength(50)]
        public string? StatusName2 { get; set; }
        [Column("Emp_Code")]
        [StringLength(50)]
        public string? EmpCode { get; set; }
        [Column("Emp_name")]
        [StringLength(250)]
        public string? EmpName { get; set; }
        [Column("Emp_ID")]
        public int? EmpId { get; set; }
        [Column("Dept_ID")]
        public int DeptId { get; set; }
        public int Location { get; set; }
        [Column("BRANCH_ID")]
        public long? BranchId { get; set; }
        [Column("USER_TYPE_ID")]
        public int? UserTypeId { get; set; }
    }
}
