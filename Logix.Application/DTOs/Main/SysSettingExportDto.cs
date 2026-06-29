using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.Main
{
    public class SysSettingExportDto
    {
        public long Id { get; set; }


        [CustomDisplay("Facility", "Hr")]
        public int? FacilityId { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("System", "Main")]
        public long? SystemId { get; set; }

        [RequiredDDL(0)]
        public long? ScreenId { get; set; }

        [StringLength(250)]
        [CustomRequired]

        public string? Name { get; set; }
        [StringLength(250)]
        [CustomDisplay("en_name", "Common")]
        public string? Name2 { get; set; }
        public int? Type { get; set; }

        [CustomRequired]
        public string? Query { get; set; }
        public long? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public class SysSettingExportEditDto
    {
        public long Id { get; set; }

        public int? FacilityId { get; set; }

        public long? SystemId { get; set; }

        public long? ScreenId { get; set; }
        [StringLength(250)]
        public string? Name { get; set; }
        [StringLength(250)]
        public string? Name2 { get; set; }
        public int? Type { get; set; }
        public string? Query { get; set; }



        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

    }
}
