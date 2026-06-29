using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.Main
{
    [Keyless]
    public partial class SysUserVw
    {
        [Column("USER_ID")]
        public long UserId { get; set; }
        [Column("Emp_name")]
        public string? EmpName { get; set; }
        [Column("Emp_Code")]
        [StringLength(30)]
        public string? EmpCode { get; set; }
        [Column("USER_FULLNAME")]
        [StringLength(50)]
        public string? UserFullname { get; set; }
        [Column("USER_EMAIL")]
        [StringLength(50)]
        public string? UserEmail { get; set; }
        [Column("USER_NAME")]
        [StringLength(50)]
        public string? UserName { get; set; }
        [Column("USER_PASSWORD")]
        public byte[]? UserPassword { get; set; }
        [Column("USER_TYPE_ID")]
        public int? UserTypeId { get; set; }
        [Column("USER_PK_ID")]
        public long? UserPkId { get; set; }
        [Column("ISDEL")]
        public bool? Isdel { get; set; }
        [Column("BRANCHS_ID")]
        [StringLength(2500)]
        public string? BranchsId { get; set; }
        [Column("Emp_ID")]
        public int? EmpId { get; set; }
        public int? Enable { get; set; }
        [Column("Groups_ID")]
        [StringLength(2500)]
        public string? GroupsId { get; set; }
        public bool? Isupdate { get; set; }
        [Column("Dept_ID")]
        public int DeptId { get; set; }
        public int Location { get; set; }
        [Column("Facility_ID")]
        public long? FacilityId { get; set; }
        [Column("Emp_Photo")]
        public int? EmpPhoto { get; set; }
        public string? Mobile { get; set; }
        public string? Signature { get; set; }
        [StringLength(500)]
        public string? GroupName { get; set; }
        [Column("Emp_Code2")]
        public int? EmpCode2 { get; set; }
        [Column("IPS")]
        public string? Ips { get; set; }
        [Column("Time_From")]
        public TimeSpan? TimeFrom { get; set; }
        [Column("Time_To")]
        public TimeSpan? TimeTo { get; set; }
        [Column("ACC_Transfer")]
        public string? AccTransfer { get; set; }
        [Column("Emp_name2")]
        public int? EmpName2 { get; set; }
        [Column("BRA_NAME")]
        public string? BraName { get; set; }
        public bool? IsDeleted { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? CreatedBy { get; set; }
        [Column("Facility_Name")]
        [StringLength(500)]
        public string? FacilityName { get; set; }
        [Column("Facility_Name2")]
        [StringLength(500)]
        public string? FacilityName2 { get; set; }
        [Column("Manager_ID")]
        public int? ManagerId { get; set; }
        [Column("Cus_Code")]
        public int? CusCode { get; set; }
        [Column("Cus_Name")]
        public int? CusName { get; set; }
        [Column("User_Photo")]
        [StringLength(500)]
        public string? UserPhoto { get; set; }
        public bool? IsAgree { get; set; }
        [Column("BRA_NAME2")]
        [StringLength(11)]
        [Unicode(false)]
        public string BraName2 { get; set; } = null!;
        public long? BcmDepartmentId { get; set; }

        public DateTime? LastLogin { get; set; }
    }
}
