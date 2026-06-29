using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpDamagedAssetsDetailDto
    {

        public long? Id { get; set; }
        public long? DisruptionAffectedTypeId { get; set; }
        public string? DisruptionNatureDescription { get; set; } = null!;
        public long? DamageAssetId { get; set; }
        public string? Name { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpDamagedAssetsDetailAddDto
    {

        [Required, Range(1, Int64.MaxValue)]
        public long? DisruptionAffectedTypeId { get; set; }
        [Required]
        public string DisruptionNatureDescription { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? DamageAssetId { get; set; }


    }

    public class BcmCmpDamagedAssetsDetailEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? DisruptionAffectedTypeId { get; set; }
        [Required]
        public string DisruptionNatureDescription { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? DamageAssetId { get; set; }
    }

    public class BcmCmpDamagedAssetsDetailFilterDto
    {


        public long? DisruptionAffectedTypeId { get; set; } = 0;
        public string DisruptionNatureDescription { get; set; } = "";
        public long? DamageAssetId { get; set; } = 0;

    }
}
