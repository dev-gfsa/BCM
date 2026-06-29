using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CR
{
    public class BcmCrPlanRecomendedFirstAidDto
    {

        public long Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }

        public long CrplanId { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmCrPlanRecomendedFirstAidAddDto
    {

        [CustomRequired("This is Required")]
        public string Name { get; set; }

        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long CrplanId { get; set; }

    }


    public class BcmCrPlanRecomendedFirstAidEditDto
    {

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string Name { get; set; }
        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long CrplanId { get; set; }

    }


}

public class BcmCrPlanRecomendedFirstAidFilterDto
{
    public string Name { get; set; } = "";
    public string? Description { get; set; } = "";

    public long CrplanId { get; set; } = 0;

}

