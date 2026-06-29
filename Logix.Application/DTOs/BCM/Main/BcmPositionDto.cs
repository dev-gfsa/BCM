using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmPositionDto //Position
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        [CustomDisplay("Name", "BCM")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        //[CustomDisplay("Parent", "BCM")]
        public long? ParentId { get; set; }
        public bool? IsDeleted { get; set; }
        public BcmPositionDto? Parent { get; set; }
    }

    public class BcmPositionAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        [CustomDisplay("Name", "BCM")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        public long? ParentId { get; set; }
    }

    public class BcmPositionEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [CustomDisplay("Name", "BCM")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        //[CustomDisplay("Parent", "BCM")]
        public long? ParentId { get; set; }
    }

    public class BcmPositionFilterDto
    {
        //public long? Id { get; set; } = 0;
        public string? Name { get; set; } = "";
        public string? Description { get; set; } = "";
        public long? ParentId { get; set; } = 0;
    }
}
