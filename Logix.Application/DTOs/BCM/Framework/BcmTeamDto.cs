using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmTeamDto //Team
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Responsibilities { get; set; }

        public long? TeamTypeId { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public BcmLookupDataDto? TeamType { get; set; } = null;
    }

    public class BcmTeamAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Responsibilities { get; set; }
        public long? TeamTypeId { get; set; }
    }

    public class BcmTeamEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Responsibilities { get; set; }
        public long? TeamTypeId { get; set; }
    }

    public class BcmTeamFilterDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Responsibilities { get; set; }
        public long? TeamTypeId { get; set; }
    }
}
