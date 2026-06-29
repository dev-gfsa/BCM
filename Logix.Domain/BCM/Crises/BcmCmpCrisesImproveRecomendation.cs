using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_CrisesImproveRecomendations")]
    public partial class BcmCmpCrisesImproveRecomendation
    {
        [Key]
        public long Id { get; set; }
        public string? Issue { get; set; }
        public string? Description { get; set; }
        public string? Recommendation { get; set; }
        public long? BcmCrisesEventId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
