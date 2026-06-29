using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtCheckListItemDto
    {
        public long Id { get; set; }
        public string? Item { get; set; }
        public int? ItemMet { get; set; }
        public string? Comment { get; set; }
        public long? ChlistExerciseMethodId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtCheckListItemAddDto
    {
        [Required]
        public string? Item { get; set; } = null!;
        [Required]
        public int? ItemMet { get; set; }

        public string? Comment { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? ChlistExerciseMethodId { get; set; }

    }

    public class BcmEtCheckListItemEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [Required]
        public string? Item { get; set; } = null!;
        [Required]
        public int? ItemMet { get; set; }

        public string? Comment { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? ChlistExerciseMethodId { get; set; }

    }

    public class BcmEtCheckListItemFilterDto
    {

        public string? Item { get; set; } = "";
        public int? ItemMet { get; set; } = 0;
        public string? Comment { get; set; } = "";
        public long? ChlistExerciseMethodId { get; set; } = 0;

    }
}
