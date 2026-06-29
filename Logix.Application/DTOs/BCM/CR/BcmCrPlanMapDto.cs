using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;
using Microsoft.AspNetCore.Http;

namespace Logix.Application.DTOs.BCM.CR
{
    public class BcmCrPlanMapDto
    {


        public long Id { get; set; }

        public string Name { get; set; }
        public string? Description { get; set; }

        public string MapFile { get; set; }

        public long CrplanId { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmCrPlanMapAddDto
    {

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        public IFormFile? File { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long CrplanId { get; set; }

    }


    public class BcmCrPlanMapEditDto
    {

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string Name { get; set; }
        public string? Description { get; set; }

        public IFormFile? File { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long CrplanId { get; set; }


    }

    public class BcmCrPlanMapFilterDto
    {

        public string Name { get; set; } = "";
        public string? Description { get; set; } = "";

        public string MapFile { get; set; } = "";

        public long CrplanId { get; set; } = 0;

    }

}