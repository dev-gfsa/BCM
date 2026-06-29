using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtParticipanetsVendorDto
    {
        [Key]
        public long Id { get; set; }
        public long? BcmVendorId { get; set; }
        public long? ExerciseId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtParticipanetsVendorEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmVendorId { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }

    }

    public class BcmEtParticipanetsVendorAddDto
    {

        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmVendorId { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ExerciseId { get; set; }

    }

    public class BcmEtParticipanetsVendorFilterDto
    {

        public long? BcmVendorId { get; set; } = 0;
        public long? ExerciseId { get; set; } = 0;

    }
}
