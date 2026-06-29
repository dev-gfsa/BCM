using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{
    [Table("BCM_ET_SimTestChangeRecommendations")]
    public partial class BcmEtSimTestChangeRecommendation
    {
        [Key]
        public long Id { get; set; }
        public string? ChangeText { get; set; }
        public int? IsRequired { get; set; }
        public string? Comments { get; set; }
        public long? SimTestMethodId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
