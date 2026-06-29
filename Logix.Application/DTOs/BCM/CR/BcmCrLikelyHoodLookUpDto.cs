using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CR
{
    public class BcmCrLikelyHoodLookUpDto
    {


        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public long Value { get; set; }

        [StringLength(255)]
        public string Color { get; set; } = null!;
        public bool IsDeleted { get; set; }

    }


    public class BcmCrLikelyHoodLookUpAddDto
    {


        [CustomRequired("This is Required")]
        public string Name { get; set; } = null!;

        [CustomRequired("This is Required")]
        public long Value { get; set; }


        [CustomRequired("This is Required")]
        public string Color { get; set; }

    }


    public class BcmCrLikelyHoodLookUpEditDto
    {

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [CustomRequired("This is Required")]
        public string Name { get; set; }

        [CustomRequired("This is Required")]
        public long Value { get; set; }


        [CustomRequired("This is Required")]
        public string Color { get; set; }


    }

    public class BcmCrLikelyHoodLookUpFilterDto
    {


        public string Name { get; set; } = "";
        public long Value { get; set; } = 0;


        public string Color { get; set; } = "";


    }
}


