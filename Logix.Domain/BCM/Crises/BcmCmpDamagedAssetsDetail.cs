using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_DamagedAssetsDetails")]
    public partial class BcmCmpDamagedAssetsDetail
    {
        [Key]
        public long Id { get; set; }
        public long? DisruptionAffectedTypeId { get; set; }
        public string DisruptionNatureDescription { get; set; } = null!;
        public long? DamageAssetId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
