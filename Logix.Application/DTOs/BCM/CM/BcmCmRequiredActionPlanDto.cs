using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.CM
{
    public class BcmCmRequiredActionPlanDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? RequestId { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public class BcmCmRequiredActionPlanAddDto
    {
        public long? Id { get; set; }
        [Required]

        public string? Name { get; set; } = null!;
        public string? Description { get; set; }

        [Required]
        [Range(1, Int64.MaxValue)]
        public long? RequestId { get; set; }


    }

    public class RequiredActionPlanAddDto
    {
        public long? Id { get; set; }

        [Required]

        public string? Name { get; set; } = null!;
        public string? Description { get; set; }
    }
    public class BcmCmRequiredActionPlanEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? Name { get; set; } = null!;
        public string? Description { get; set; }

        [Required]
        [Range(1, Int64.MaxValue)]
        public long? RequestId { get; set; }


    }
    public class BcmCmRequiredActionPlanFilterDto
    {

        public string? Name { get; set; } = "";
        public string? Description { get; set; } = "";
        public long? RequestId { get; set; } = 0;
        public long? StateApproval { get; set; } = 0;



    }
}
