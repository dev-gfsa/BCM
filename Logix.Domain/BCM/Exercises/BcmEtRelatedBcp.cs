using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Excersise
{
    [Table("BCM_ET_RelatedBCP")]
    public partial class BcmEtRelatedBcp
    {
        [Key]
        public long Id { get; set; }
        [Column("BCPIdd")]
        public long? Bcpidd { get; set; }
        [Column("ET_ExerciseId")]
        public long? EtExerciseId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
