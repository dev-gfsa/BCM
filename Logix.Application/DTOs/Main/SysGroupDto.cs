using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.Main
{
    public class SysGroupFilterDto
    {
        public int? SystemId { get; set; }
        public string? GroupName { get; set; } = "";

        public string? Description { get; set; }
        public int? Id { get; set; }
        public string? SystemName { get; set; }
    }

    public class SysGroupDto
    {
        public int? GroupId { get; set; }
        [CustomRequired]
        [CustomDisplay("GroupName", "Main")]
        [StringLength(500)]
        public string? GroupName { get; set; }
        public string? Description { get; set; }
        public int? SystemId { get; set; }

        public bool? Isdel { get; set; }

        public long? UserId { get; set; }

        [StringLength(2555)]
        public string? AppStatusFrom { get; set; }

        [StringLength(2555)]
        public string? AppStatusTo { get; set; }

        [StringLength(2555)]
        public string? DashboardWidget { get; set; }

        public long? FacilityId { get; set; }

        public TimeSpan? TimeFrom { get; set; }

        public TimeSpan? TimeTo { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }


    public class SysGroupAddDto
    {
        public int? GroupId { get; set; }
        [CustomRequired]
        [CustomDisplay("GroupName", "Main")]
        [StringLength(500)]
        public string? GroupName { get; set; }

        public string? Description { get; set; }
    }


    public class SysGroupEditDto
    {
        public int GroupId { get; set; }
        [CustomRequired]
        [CustomDisplay("GroupName", "Main")]
        [StringLength(500)]
        public string? GroupName { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("System", "Main")]
        public int? SystemId { get; set; }

        [StringLength(2555)]
        public string? DashboardWidget { get; set; }
        //only for display
        public bool HasAutomationSys { get; set; } = false;

        public string? Description { get; set; }

        //public long? ModifiedBy { get; set; }
        //[Column(TypeName = "datetime")]
        //public DateTime? ModifiedOn { get; set; }
    }

    public class CopyGroupVM
    {
        [RequiredDDL(0)]
        public int? GroupId { get; set; }
        [RequiredDDL(0)]
        public int? GroupId2 { get; set; }
    }
}
