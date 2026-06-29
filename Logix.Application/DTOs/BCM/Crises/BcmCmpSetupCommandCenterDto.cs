using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpSetupCommandCenterDto
    {

        public long Id { get; set; }
        public string? Requirment { get; set; }
        public long? ResponsibleTeam { get; set; }
        public long? PrimaryContact { get; set; }
        public long? SecondaryContact { get; set; }
        public long? CommandCenterId { get; set; }


        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpSetupCommandCenterAddDto
    {

        [Required]
        public string? Requirment { get; set; } = null!;
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ResponsibleTeam { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? PrimaryContact { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? SecondaryContact { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? CommandCenterId { get; set; }



    }

    public class BcmCmpSetupCommandCenterEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]

        public string? Requirment { get; set; } = null!;
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ResponsibleTeam { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? PrimaryContact { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? SecondaryContact { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? CommandCenterId { get; set; }


    }

    public class BcmCmpSetupCommandCenterFilterDto
    {


        public string? Requirment { get; set; } = "";
        public long? ResponsibleTeam { get; set; } = 0;
        public long? PrimaryContact { get; set; } = 0;
        public long? SecondaryContact { get; set; } = 0;
        public long? CommandCenterId { get; set; } = 0;


    }
}
