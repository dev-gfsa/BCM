using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Risk
{
    [Table("BCM_Risk_TreatmentSupportingDocs")]
    public partial class BcmRiskTreatmentSupportingDoc
    {
        [Key]
        public long Id { get; set; }

        [Column("docId")]
        public long? DocId { get; set; }

        public long? RiskTreatmentId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
