using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtTableTopPersonsInvolvedDto
    {
        public long Id { get; set; }
        public long? BcmPersonId { get; set; }
        public long? Designation { get; set; }

        public long? TopTestMethodId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmEtTableTopPersonsInvolvedAddDto
    {

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmPersonId { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? Designation { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]

        public long? TopTestMethodId { get; set; }

    }

    public class BcmEtTableTopPersonsInvolvedEditDto
    {
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmPersonId { get; set; }
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? Designation { get; set; }

        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? TopTestMethodId { get; set; }


    }

    public class BcmEtTableTopPersonsInvolvedFilterDto
    {

        public long? BcmPersonId { get; set; } = 0;
        public long? Designation { get; set; } = 0;

        public long? TopTestMethodId { get; set; } = 0;

    }
}
