using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.WCP
{
    public class BcmWcpInformationTypeDto
    {
        public long Id { get; set; }

        public string? InformationType { get; set; }
        public bool IsDeleted { get; set; }
    }


    public class BcmWcpInformationTypeAddDto
    {

        [CustomRequired("This is Required")]
        public string? InformationType { get; set; }
        public bool? IsDeleted { get; set; }

    }


    public class BcmWcpInformationTypeEditDto

    {

        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? InformationType { get; set; }

    }

    public class BcmWcpInformationTypeFilterDto
    {
        public long? Id { get; set; }

        public string? InformationType { get; set; }


    }

}
