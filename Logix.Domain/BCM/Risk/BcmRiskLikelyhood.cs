using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Risk
{
    [Table("BCM_Risk_Likelyhood")]
    public partial class BcmRiskLikelyhood
    {
        [Key]
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? Score { get; set; }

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
