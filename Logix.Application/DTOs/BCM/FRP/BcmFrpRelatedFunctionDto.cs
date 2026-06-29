using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.FRP
{
    public class BcmFrpRelatedFunctionDto
    {
        public long Id { get; set; }
        public long FunctionId { get; set; }

        public string Purpose { get; set; } = null!;
        public long KeyPerson { get; set; }
        public long Designation { get; set; }

        public long FunctionRPId { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmFrpRelatedFunctionAddDto
    {

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long FunctionId { get; set; }

        [CustomRequired("This is Required")]
        public string Purpose { get; set; } = null!;

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long KeyPerson { get; set; }


        public long Designation { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long FunctionRPId { get; set; }


    }


    public class BcmFrpRelatedFunctionEditDto
    {

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long Id { get; set; }


        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long FunctionId { get; set; }

        [CustomRequired("This is Required")]
        public string Purpose { get; set; } = null!;

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long KeyPerson { get; set; }


        public long Designation { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long FunctionRPId { get; set; }


    }

    public class BcmFrpRelatedFunctionFilterDto
    {
        public long FunctionId { get; set; }

        public string Purpose { get; set; } = null!;
        public long KeyPerson { get; set; }
        public long Designation { get; set; }

        public long FunctionRPId { get; set; }

    }


}
