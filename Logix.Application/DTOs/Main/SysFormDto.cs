using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;
using Logix.Domain.Base;
using Microsoft.AspNetCore.Http;

namespace Logix.Application.DTOs.Main
{
    public class SysFormDto : TraceEntity
    {
        public long? Id { get; set; }
        [CustomRequired]
        [CustomDisplay("ar_name", "Common")]
        [StringLength(50)]
        public string? Name1 { get; set; }

        [StringLength(50)]
        public string? Name2 { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("System", "Main")]
        public long? SystemId { get; set; }
        public IFormFile? FileUploaded { get; set; }
        [StringLength(150)]
        public string? Url { get; set; }
    }

    public class SysFormEditDto
    {
        public long? Id { get; set; }

        [CustomRequired]
        [CustomDisplay("ar_name", "Common")]
        [StringLength(50)]
        public string? Name1 { get; set; }

        [StringLength(50)]
        public string? Name2 { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("System", "Main")]
        public long? SystemId { get; set; }
        public IFormFile? FileUploaded { get; set; }
        [StringLength(150)]
        public string? Url { get; set; }

        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
