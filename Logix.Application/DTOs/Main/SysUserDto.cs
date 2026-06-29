using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Application.Validators;
using Microsoft.AspNetCore.Http;

namespace Logix.Application.DTOs.Main
{
    public class SysUserfilterDto
    {

        [CustomDisplay("branch", "Common")]
        public long? BranchId { get; set; }
        [CustomDisplay("Enable2FA", "Main")]
        public int? Enable { get; set; }

        [CustomDisplay("GGroup", "Main")]

        public string? GroupsId { get; set; }
        [StringLength(50)]
        public string? UserFullname { get; set; }
        [CustomDisplay("Emp", "Main")]
        public string? EmpCode { get; set; }

    }
    public class SysUserDto
    {
        public long UserId { get; set; }

        [StringLength(50)]
        public string? UserFullname { get; set; }

        [StringLength(50)]
        [CustomDisplay("email", "Common")]
        [CustomRequired]
        public string? Email { get; set; }

        [StringLength(50)]
        [CustomDisplay("email", "Common")]
        [CustomRequired]
        public string? UserEmail { get; set; }

        [CustomDisplay("Username", "Main")]
        [CustomRequired]
        public string UserName { get; set; } = null!;

        [CustomDisplay("Password", "Main")]
        [CustomRequired]
        public byte[]? UserPassword { get; set; }

        public string? PasswordHash { get; set; }


        [CustomDisplay("UserType", "Main")]
        public int? UserTypeId { get; set; }

        public long? UserPkId { get; set; }

        public bool? Isdel { get; set; }



        [CustomRequired]
        [CustomDisplay("Emp", "Main")]
        public long? EmpId { get; set; }
        [CustomDisplay("Enable2FA", "Main")]
        public int? Enable { get; set; }

        [StringLength(2500)]
        [CustomDisplay("GGroup", "Main")]
        [RequiredDDL(0)]
        public string? GroupsId { get; set; }

        [StringLength(2555)]
        public string? DashboardWidget { get; set; }
        public bool? Isupdate { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("CompanyFacility", "Main")]
        public long? FacilityId { get; set; }
        public string? Signature { get; set; }

        public string? Ips { get; set; }

        [CustomDisplay("StartTime", "Main")]
        public TimeSpan? TimeFrom { get; set; }

        [CustomDisplay("EndTime", "Main")]
        public TimeSpan? TimeTo { get; set; }

        public string? AccTransfer { get; set; }

        public string? WhTransactionType { get; set; }

        public int? SalesType { get; set; }

        public long? CusId { get; set; }

        [StringLength(100)]
        public string? ConnectionId { get; set; }

        public long? SupId { get; set; }

        [StringLength(500)]
        public string? UserPhoto { get; set; }

        public string? ProjectsId { get; set; }
        public bool? IsAgree { get; set; }

        public bool? TwoFactor { get; set; }

        [CustomDisplay("Type2FA", "Main")]
        public int? TwoFactorType { get; set; }

        [StringLength(50)]
        public string? Otp { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? OtpExpiry { get; set; }

        public long? CandId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? LastLogin { get; set; }

        [StringLength(50)]
        public string? SsoToken { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? SsoTokenExpiryDate { get; set; }

        public long? CreatedBy { get; set; }
        public string? Mobile { get; set; }
    }


    public class SysUserAddDto
    {
        public long? UserId { get; set; }

        [StringLength(50)]
        public string? UserFullname { get; set; }

        [StringLength(50)]
        [CustomDisplay("email", "Common")]
        [CustomRequired]
        public string? Email { get; set; }

        [CustomDisplay("Username", "Main")]
        [CustomRequired]
        public string UserName { get; set; } = null!;

        [CustomDisplay("PasswordHash", "Main")]
        [CustomRequired]
        public string? PasswordHash { get; set; }


        [Required]
        public string? Mobile { get; set; } = null!;

        public bool? Isdel { get; set; }



        [CustomRequired]
        [CustomDisplay("Emp", "Main")]
        public long? EmpId { get; set; }
        [CustomDisplay("Enable2FA", "Main")]
        public int? Enable { get; set; }

        [StringLength(2500)]
        [CustomDisplay("GGroup", "Main")]
        [RequiredDDL(0)]
        public string? GroupsId { get; set; }



        public long? SupId { get; set; }

        [StringLength(500)]
        public string? UserPhoto { get; set; }

        public IFormFile? Photo { get; set; }

        [Required]
        public bool? IsAgree { get; set; } = null!;


        public long? CreatedBy { get; set; }
    }
    public class SysUserEditDto
    {
        public long UserId { get; set; }

        [CustomDisplay("Username", "Main")]
        [CustomRequired]

        public string UserName { get; set; } = null!;
        [CustomRequired]
        public string? StringUserPassword { get; set; } //password insert by user

        [CustomDisplay("Password", "Main")]

        //public byte[]? UserPassword { get; set; } //encrypt password

        [StringLength(50)]
        public string? UserFullname { get; set; }
        [Required]
        public string? Mobile { get; set; }

        [StringLength(50)]
        [CustomDisplay("email", "Common")]
        [CustomRequired]
        public string? UserEmail { get; set; }


        public string? GroupsId { get; set; }
        [CustomDisplay("branch", "Common")]

        public string? EmpCode { get; set; }
        [Required]
        public bool? IsAgree { get; set; } = null!;

        [CustomDisplay("Emp", "Main")]
        public long? EmpId { get; set; }

        public IFormFile? Photo { get; set; }

        public string? UserPhoto { get; set; }

        public int? Enable { get; set; }


        public long? ModifiedBy { get; set; }


    }


    public class SysUserEditprofilDto
    {
        public long Id { get; set; }
        [CustomDisplay("Username", "Main")]
        [CustomRequired]
        public string? UserName { get; set; } = null!;

        [Required]
        public string? Mobile { get; set; } = null!;
        [StringLength(50)]
        public string? UserFullname { get; set; }

        [StringLength(50)]
        [CustomDisplay("email", "Common")]
        [CustomRequired]
        public string? UserEmail { get; set; }

        [CustomDisplay("Emp", "Main")]
        public int? EmpId { get; set; }

        public IFormFile? Photo { get; set; }

        public string? UserPhoto { get; set; }


    }


    public class ChangepasswordDto
    {


        [CustomRequired]
        public string oldPassword { get; set; } = null!;
        [CustomRequired]
        public string newPassword { get; set; } = null!;
    }
    public class SysUserFilterDto
    {
        public long? Id { get; set; }
        [StringLength(50)]
        public string? UserFullname { get; set; }
        [StringLength(50)]
        public string? Email { get; set; }
        public string? UserName { get; set; } = null!;
        public string? PasswordHash { get; set; }
        public int? UserTypeId { get; set; }

        public long? FacilityId { get; set; }

        public string? EmpCode { get; set; }

        public string? GroupsId { get; set; }

        public int? Enable { get; set; }

        public string? GroupName { get; set; }

        public string? lastLogin { get; set; }
    }
}