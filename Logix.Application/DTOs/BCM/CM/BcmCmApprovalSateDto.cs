using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.CM
{
    public class BcmCmApprovalSateDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Color { get; set; }

        public long? Value { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmCmApprovalSateRepo
    {
        public long Id { get; set; }
        public string? Name { get; set; }

        public string? Color { get; set; }

        public int? count { get; set; }




    }


    public class BcmCmApprovalSateAddDto
    {
        public long? Id { get; set; }
        [Required]
        public string? Name { get; set; } = null!;
        public string? Description { get; set; }
        [Required]
        public string? Color { get; set; } = null!;
        public long? Value { get; set; }


    }


    public class BcmCmApprovalSateEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required]
        public string? Name { get; set; } = null!;
        public string? Description { get; set; }
        [Required]
        public string? Color { get; set; } = null!;

        public long? Value { get; set; }


    }



    public class BcmCmApprovalSateFilterDto
    {

        public string? Name { get; set; } = "";
        public string? Description { get; set; } = "";
        public string? Color { get; set; } = "";


    }
}
