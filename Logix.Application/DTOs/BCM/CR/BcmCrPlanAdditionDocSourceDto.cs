using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;
using Microsoft.AspNetCore.Http;

namespace Logix.Application.DTOs.BCM.CR
{
    public class BcmCrPlanAdditionDocSourceDto
    {

        public long Id { get; set; }

        public string Name { get; set; }

        public string SourcesFile { get; set; }

        public long CrplanId { get; set; }
        public bool IsDeleted { get; set; }
    }


    public class BcmCrPlanAdditionDocSourceAddDto

    {
        [CustomRequired("This is Required")]
        public string Name { get; set; }

        public IFormFile? File { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long CrplanId { get; set; }

    }


    public class BcmCrPlanAdditionDocSourceEditDto

    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string Name { get; set; }

        public IFormFile? File { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long CrplanId { get; set; }

    }

    public class BcmCrPlanAdditionDocSourceFilterDto

    {
        public string Name { get; set; } = "";

        public string SourcesFile { get; set; } = "";

        public long CrplanId { get; set; } = 0;

    }

}
