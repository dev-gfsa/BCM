using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtCalenderYearDto
    {

        public long Id { get; set; }

        public string? Year { get; set; }
        public int? IsActive { get; set; }

        public bool IsDeleted { get; set; }

    }

    public class BcmEtCalenderYearAddDto
    {

        public long? Id { get; set; }

        [Required]
        [StringLength(4)]
        public string? Year { get; set; } = null!;


        [Required]
        [Range(0, 1)]
        public int? IsActive { get; set; }



    }
    public class BcmEtCalenderYearEditeDto
    {

        [Required]
        [Range(0, Int64.MaxValue)]
        public long Id { get; set; }
        [StringLength(4)]
        [Required]
        public string? Year { get; set; } = null!;

        [Required]
        [Range(0, 1)]
        public int? IsActive { get; set; }



    }

    public class BcmEtCalenderYearFilterDto
    {



        public string? Year { get; set; } = "";

        public int? IsActive { get; set; } = null;



    }
}
