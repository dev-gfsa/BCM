using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtLessonsLearnedDto
    {


        public long Id { get; set; }
        public string? Text { get; set; }

        public long? SimTestMethodId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtLessonsLearnedAddDto
    {


        [Required]
        public string? Text { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; }

    }

    public class BcmEtLessonsLearnedEditDto
    {

        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? Text { get; set; } = null!;
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; }

    }

    public class BcmEtLessonsLearnedFilterDto
    {



        public string? Text { get; set; }

        public long? SimTestMethodId { get; set; }

    }
}
