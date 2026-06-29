using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.Main
{
    [Table("SYS_USER")]
    public partial class SysUser
    {
        [Key]
        [Column("USER_ID")]
        public long UserId { get; set; }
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
        [Column("Facility_ID")]
        public long? FacilityId { get; set; }
        public string? Signature { get; set; }
        [Column("IPS")]
        public string? Ips { get; set; }
        [Column("Time_From")]
        public TimeSpan? TimeFrom { get; set; }
        [Column("Time_To")]
        public TimeSpan? TimeTo { get; set; }
        [Column("ACC_Transfer")]
        public string? AccTransfer { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        [Column("User_Photo")]
        [StringLength(500)]
        public string? UserPhoto { get; set; }
        public bool? IsAgree { get; set; }
        public string? Mobile { get; set; }

        public DateTime? LastLogin { get; set; }
    }

}
