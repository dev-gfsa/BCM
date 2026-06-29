using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BCP
{
    public class BcmBcpResponsiblePartyTypeDto //BcpResponsiblePartyType
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmBcpResponsiblePartyTypeAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
    }

    public class BcmBcpResponsiblePartyTypeEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
    }

    public class BcmBcpResponsiblePartyTypeFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
    }
}
