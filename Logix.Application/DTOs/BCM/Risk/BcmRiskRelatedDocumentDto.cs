using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_RelatedDocuments")]
    public partial class BcmRiskRelatedDocumentDto
    {
        public long Id { get; set; }

        public long? DocumentId { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmRiskRelatedDocumentEditDto
    {
        public long Id { get; set; }

        public long? DocumentId { get; set; }

        public long? Risksid { get; set; }
    }
    public partial class BcmRiskRelatedDocumentFilterDto
    {
        public long Id { get; set; }

        public long? DocumentId { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }
}

