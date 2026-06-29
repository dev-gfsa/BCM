using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CR
{
    public class BcmCrResponseMeasureDto

    {

        public long Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }

        public string? PreProcedure { get; set; }

        public string? DuringProcedure { get; set; }

        public string? AfterProcedure { get; set; }

        public long CrplanId { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmCrResponseMeasureAddDto
    {

        [CustomRequired("This is Required")]
        public string Name { get; set; }
        public string? Description { get; set; }

        public string? PreProcedure { get; set; }

        public string? DuringProcedure { get; set; }

        public string? AfterProcedure { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long CrplanId { get; set; }

    }


    public class BcmCrResponseMeasureEditDto
    {

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string Name { get; set; }
        public string? Description { get; set; }

        public string? PreProcedure { get; set; }

        public string? DuringProcedure { get; set; }

        public string? AfterProcedure { get; set; }


        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long CrplanId { get; set; }


    }

    public class BcmCrResponseMeasureFilterDto
    {


        public string Name { get; set; } = "";
        public string? Description { get; set; } = "";


        public string? PreProcedure { get; set; } = "";

        public string? DuringProcedure { get; set; } = "";

        public string? AfterProcedure { get; set; } = "";

        public long CrplanId { get; set; } = 0;

    }
}

