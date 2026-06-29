using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.ATP
{
    [Table("BCM_ATP_Training")]
    public partial class BcmAtpTraining
    {
        [Key]
        public long Id { get; set; }

        public long? TypeoftrainingId { get; set; }

        public string? Frequency { get; set; }

        public long? SuggestedParticipants { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
