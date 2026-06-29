using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CR
{
    public class BcmCrEmergencyContactDto
    {
        public long Id { get; set; }

        public string EmergencyFunction { get; set; }

        public string? Contact { get; set; }

        public long CrplanId { get; set; }

        public bool IsDeleted { get; set; }


    }

    public class BcmCrEmergencyContactAddDto
    {

        public string? EmergencyFunction { get; set; }


        public string? Contact { get; set; }


        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long CrplanId { get; set; }

    }


    public class BcmCrEmergencyContactEditDto
    {

        public long Id { get; set; }


        public string? EmergencyFunction { get; set; }


        public string? Contact { get; set; }



    }

    public class BcmCrEmergencyContactFilterDto
    {

        public string EmergencyFunction { get; set; } = "";

        public string? Contact { get; set; } = "";

        public long CrplanId { get; set; } = 0;

    }
}
