using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_AssetTypes")]
    public partial class BcmCmpAssetType
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedBy { get; set; }
        public long? CreatedOn { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedBy { get; set; }
        public long? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }

        public string? Color { get; set; }
    }
}
