using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_TreatmentSupportingDocs")]
    public partial class BcmRiskTreatmentSupportingDocDto
    {
        public long Id { get; set; }

        [Column("docId")]
        public long? DocId { get; set; }

        public long? RiskTreatmentId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmRiskTreatmentSupportingDocEditDto
    {
        public long Id { get; set; }

        [Column("docId")]
        public long? DocId { get; set; }

        public long? RiskTreatmentId { get; set; }
    }
    public partial class BcmRiskTreatmentSupportingDocFilterDto
    {
        public long Id { get; set; }

        [Column("docId")]
        public long? DocId { get; set; }

        public long? RiskTreatmentId { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
