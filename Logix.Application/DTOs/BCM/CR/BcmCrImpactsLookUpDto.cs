using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CR
{
    public class BcmCrImpactsLookUpDto
    {

        public long Id { get; set; }
        public string Name { get; set; }
        public long Value { get; set; }

        public string Color { get; set; }

        public bool IsDeleted { get; set; }


    }


    public class BcmCrImpactsLookUpAddDto
    {

        [CustomRequired("This is Required")]
        public string Name { get; set; }

        [CustomRequired("This is Required")]
        public long Value { get; set; }


        public string Color { get; set; }

    }


    public class BcmCrImpactsLookUpEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string Name { get; set; }

        [CustomRequired("This is Required")]
        public long Value { get; set; }

        public string Color { get; set; }


    }

    public class BcmCrImpactsLookUpFilterDto
    {


        public string Name { get; set; } = "";
        public long Value { get; set; } = 0;
        public string Color { get; set; } = "";


    }
}
