using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Risk
{
    [Table("BCM_Risk_Rating")]
    public partial class BcmRiskRating
    {
        [Key]
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? MakimumValue { get; set; }

        public long? MinimumValue { get; set; }

        public string? Description { get; set; }

        public string? Color { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
