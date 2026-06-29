using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtRelatedBcpDto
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
    public class BcmEtRelatedBcpAddDto
    {

        [Required]
        [Range(1, Int64.MaxValue)]
        public long? Bcpidd { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? EtExerciseId { get; set; }

    }

    public class BcmEtRelatedBcpEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? Bcpidd { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? EtExerciseId { get; set; }

    }

    public class BcmEtRelatedBcpFiterDto
    {



        public long? Bcpidd { get; set; } = 0;

        public long? EtExerciseId { get; set; } = 0;

    }
}
