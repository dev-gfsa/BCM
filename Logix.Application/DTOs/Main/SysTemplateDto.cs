using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Application.Validators;
using Microsoft.AspNetCore.Http;

namespace Logix.Application.DTOs.Main
{
    public class SysTemplateDto
    {
        public int? Id { get; set; }

        [CustomRequired]
        [CustomDisplay("TTemplateTitle", "SAL")]
        [StringLength(50)]
        public string? Name { get; set; }

        //Detailes is required only if the TypeId=1 (means text). so we check in the controller
        [Column("DETAILES", TypeName = "ntext")]
        public string? Detailes { get; set; }

        public long? ScreenId { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("type", "Common")]
        public int? TypeId { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("SSystem", "SAL")]
        public int? SystemId { get; set; }

        public IFormFile? FileUploaded { get; set; }
        public string? Url { get; set; }

        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public class SysTemplateEditDto
    {
        public int? Id { get; set; }

        [CustomRequired]
        [CustomDisplay("TTemplateTitle", "SAL")]
        [StringLength(50)]
        public string? Name { get; set; }
        [Column("DETAILES", TypeName = "ntext")]
        public string? Detailes { get; set; }

        public long? ScreenId { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("type", "Common")]
        public int? TypeId { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("SSystem", "SAL")]
        public int? SystemId { get; set; }
        public IFormFile? FileUploaded { get; set; }
        public string? Url { get; set; }

        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
