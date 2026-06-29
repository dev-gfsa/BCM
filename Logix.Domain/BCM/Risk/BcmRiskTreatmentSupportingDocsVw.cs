using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Risk
{
    [Keyless]
    public partial class BcmRiskTreatmentSupportingDocsVw
    {
        public long Id { get; set; }

        [Column("docId")]
        public long? DocId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? ExpiryDate { get; set; }

        public string? AccessPermission { get; set; }

        [Column("URL")]
        public string? Url { get; set; }

        public long? RiskTreatmentId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
