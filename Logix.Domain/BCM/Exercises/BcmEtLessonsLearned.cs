using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{

    [Table("BCM_ET_Lessons_Learned")]
    public partial class BcmEtLessonsLearned
    {
        [Key]
        public long Id { get; set; }
        public string? Text { get; set; }
        [Column("Sim_TestMethodId")]
        public long? SimTestMethodId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
