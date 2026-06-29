using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmContactDto //Contact
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        [CustomDisplay("Name", "BCM")]
        public string? Name { get; set; }

        [CustomDisplay("Mobile", "BCM")]
        public string? Mobile { get; set; }

        [CustomDisplay("Landline", "BCM")]
        public string? Landline { get; set; }

        [CustomDisplay("Email", "BCM")]
        public string? Email { get; set; }

        //[CustomDisplay("Position", "BCM")]
        //public long? PositionId { get; set; }
        public long? BcmPositionId { get; set; }
        //public string? Position { get; set; }
        [CustomDisplay("Type", "BCM")]
        public long? Type { get; set; }

        [StringLength(10)]
        [CustomDisplay("StartTime", "BCM")]
        public string? StartTime { get; set; }

        [StringLength(10)]
        [CustomDisplay("EndTime", "BCM")]
        public string? EndTime { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmPositionDto? BcmPosition { get; set; } = null;
    }

    public class BcmContactAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [CustomDisplay("Name", "BCM")]
        public string? Name { get; set; }

        [CustomDisplay("Mobile", "BCM")]
        public string? Mobile { get; set; }

        [CustomDisplay("Landline", "BCM")]
        public string? Landline { get; set; }

        [CustomDisplay("Email", "BCM")]
        public string? Email { get; set; }

        //[CustomDisplay("Position", "BCM")]
        //public long? PositionId { get; set; }
        public long? BcmPositionId { get; set; }
        //public string? Position { get; set; }
        [CustomDisplay("Type", "BCM")]
        public long? Type { get; set; }

        [StringLength(10)]
        [CustomDisplay("StartTime", "BCM")]
        public string? StartTime { get; set; }

        [StringLength(10)]
        [CustomDisplay("EndTime", "BCM")]
        public string? EndTime { get; set; }
    }

    public class BcmContactEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }


        [CustomRequired("This is Required")]
        [CustomDisplay("Name", "BCM")]
        public string? Name { get; set; }

        [CustomDisplay("Mobile", "BCM")]
        public string? Mobile { get; set; }

        [CustomDisplay("Landline", "BCM")]
        public string? Landline { get; set; }

        [CustomDisplay("Email", "BCM")]
        public string? Email { get; set; }

        [CustomDisplay("Position", "BCM")]
        public long? BcmPositionId { get; set; }
        //public string? Position { get; set; }
        [CustomDisplay("Type", "BCM")]
        public long? Type { get; set; }

        [StringLength(10)]
        [CustomDisplay("StartTime", "BCM")]
        public string? StartTime { get; set; }

        [StringLength(10)]
        [CustomDisplay("EndTime", "BCM")]
        public string? EndTime { get; set; }

    }
    public class BcmContactFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Mobile { get; set; } = string.Empty;
        public string? Landline { get; set; } = string.Empty;
        public string? Email { get; set; } = string.Empty;
        public long? Type { get; set; } = null;
        public long? BcmPositionId { get; set; } = null;
        public string? StartTime { get; set; } = string.Empty;
        public string? EndTime { get; set; } = string.Empty;
    }

}
