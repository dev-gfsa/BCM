using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.WCP
{
    public class BcmWcpMediaPressReleaseTypeDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        public bool IsDeleted { get; set; }
    }

    public class BcmWcpMediaPressReleaseTypeAddDto

    {

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }



    }


    public class BcmWcpMediaPressReleaseTypeEditDto

    {

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }



    }

    public class BcmWcpMediaPressReleaseTypeFilterDto
    {

        public string? Name { get; set; }
        public string? Description { get; set; }





    }

}


