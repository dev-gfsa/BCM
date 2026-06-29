using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.FRP
{
    public class BcmFrpFunctionProcessDto
    {
        public long Id { get; set; }

        public string Name { get; set; } = null!;

        public string Details { get; set; } = null!;
        public string Frequency { get; set; } = null!;
        public long PrimaryPerson { get; set; }
        public long AlternativePersom { get; set; }

        public long FunctionRPId { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmFrpFunctionProcessAddDto
    {

        [CustomRequired("This is Required")]
        public string Name { get; set; } = null!;

        [CustomRequired("This is Required")]
        public string Details { get; set; } = null!;
        [CustomRequired("This is Required")]
        public string Frequency { get; set; } = null!;


        public long PrimaryPerson { get; set; }


        public long AlternativePersom { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long FunctionRPId { get; set; }

    }


    public class BcmFrpFunctionProcessEditDto


    {

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string Name { get; set; } = null!;

        [CustomRequired("This is Required")]
        public string Details { get; set; } = null!;
        [CustomRequired("This is Required")]
        public string Frequency { get; set; } = null!;


        public long PrimaryPerson { get; set; }


        public long AlternativePersom { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long FunctionRPId { get; set; }



    }

    public class BcmFrpFunctionProcessFilterDto
    {

        public string Name { get; set; } = null!;

        public string Details { get; set; } = null!;
        public string Frequency { get; set; } = null!;
        public long PrimaryPerson { get; set; }
        public long AlternativePersom { get; set; }

        public long FunctionRPId { get; set; }

    }


}
