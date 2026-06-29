using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.WCP
{
    public class BcmSocialMediaDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        public bool IsDeleted { get; set; }
    }

    public class BcmSocialMediaAddDto

    {

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }



    }


    public class BcmSocialMediaEditDto

    {

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }


    }

    public class BcmSocialMediaFilterDto
    {

        public string? Name { get; set; }
        public string? Description { get; set; } = "";





    }

}


