using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpCommandCenterDto
    {


        public long Id { get; set; }
        public string? Name { get; set; }
        public long? CenterChairId { get; set; }
        public string? Responsibility { get; set; }
        public long? PrimaryLocationId { get; set; }
        public long? AlternateLocationId { get; set; }
        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpCommandCenterAddDto
    {

        [Required]
        public string? Name { get; set; } = null!;
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? CenterChairId { get; set; }

        public string? Responsibility { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? PrimaryLocationId { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? AlternateLocationId { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? PlanId { get; set; }

    }

    public class BcmCmpCommandCenterEditDto
    {

        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [Required]
        public string? Name { get; set; } = null!;
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? CenterChairId { get; set; }
        public string? Responsibility { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? PrimaryLocationId { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? AlternateLocationId { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? PlanId { get; set; }

    }

    public class CommandCenter
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public long? CenterChairId { get; set; }
        [Column("Positions_Name")]
        public string? PositionsName { get; set; }
        public string? Responsibility { get; set; }
        [Column("PrimaryLocation_Name")]
        public string? PrimaryLocationName { get; set; }
        public long? PrimaryLocationId { get; set; }
        public long? AlternateLocationId { get; set; }
        [Column("AlternateLocation_Name")]
        public string? AlternateLocationName { get; set; }

        public List<BcmCmpSetupCommandCenterVw?> SetupCommandCenters { get; set; }

    }

    public class BcmCmpCommandCenterFilterDto
    {

        public string? Name { get; set; } = "";
        public long? CenterChairId { get; set; } = 0;
        public string? Responsibility { get; set; } = "";
        public long? PrimaryLocationId { get; set; } = 0;
        public long? AlternateLocationId { get; set; } = 0;
        public long? PlanId { get; set; } = 0;

    }
}
