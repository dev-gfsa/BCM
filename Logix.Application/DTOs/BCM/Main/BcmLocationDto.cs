using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;
using Microsoft.AspNetCore.Http;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmLocationDto //BcmLocation
    {
        public long? Id { get; set; }

        //[CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? LocationAddress { get; set; }
        public string? BusinessImpact { get; set; }
        public string? DrivingDirectionMap { get; set; }
        public string? LocationCoordinate { get; set; }


        public long? CountryId { get; set; }
        public long? LocationTypeId { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public BcmLookupDataDto? Country { get; set; } = null;
        public BcmLookupDataDto? LocationType { get; set; } = null;
    }

    public class BcmLocationAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? LocationAddress { get; set; }
        public string? BusinessImpact { get; set; }
        public string? DrivingDirectionMap { get; set; }
        public string? LocationCoordinate { get; set; }
        public IFormFile? File { get; set; }

        public long? CountryId { get; set; }
        public long? LocationTypeId { get; set; }
    }

    public class BcmLocationEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? LocationAddress { get; set; }
        public string? BusinessImpact { get; set; }
        public string? DrivingDirectionMap { get; set; }
        public string? LocationCoordinate { get; set; }
        public IFormFile? File { get; set; }

        public long? CountryId { get; set; }
        public long? LocationTypeId { get; set; }

    }
    public class BcmLocationFilterDto
    {
        public long? Id { get; set; }
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;
        public string? LocationAddress { get; set; } = string.Empty;
        public string? BusinessImpact { get; set; } = string.Empty;
        public string? DrivingDirectionMap { get; set; } = string.Empty;
        public string? LocationCoordinate { get; set; } = string.Empty;
        public long? CountryId { get; set; } = null;
        public long? LocationTypeId { get; set; } = null;
    }
}
