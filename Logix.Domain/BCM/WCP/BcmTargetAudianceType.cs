using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.WCP

{
    [Table("BCM_TargetAudianceTypes")]
    public partial class BcmTargetAudianceType
    {
        [Key]
        public long Id { get; set; }

        public string Name { get; set; } = null!;

        [Column("description")]
        public string? Description { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
