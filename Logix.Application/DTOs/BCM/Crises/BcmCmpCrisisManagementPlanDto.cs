using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpCrisisManagementPlanDto
    {

        public long Id { get; set; }

        public string Name { get; set; } = null!;
        public string? Description { get; set; }


        public long? CrisesEventId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpCrisisManagementPlanAddDto
    {


        [Required]

        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]

        public long? CrisesEventId { get; set; }



    }

    public class BcmCmpCrisisManagementPlanEditDto
    {

        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        [Required]
        [Range(1, Int64.MaxValue)]

        public long? CrisesEventId { get; set; }


    }

    public class BcmCmpCrisisManagementPlanFilterDto
    {

        public string? Name { get; set; } = null!;
        public string? Description { get; set; }


        public long? CrisesEventId { get; set; } = 0;


    }
}
