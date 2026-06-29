using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmApplicationContactDto //ApplicationContact
    {
        public long? Id { get; set; }

        public long? BcmApplicationId { get; set; }
        public long? BcmContactId { get; set; }
        public bool? IsDeleted { get; set; } = false;

        public BcmContactDto? BcmContact { get; set; } = null;
        public BcmApplicationDto? BcmApplication { get; set; } = null;
    }

    public class BcmApplicationContactAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long BcmApplicationId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmContactId { get; set; }
    }

    public class BcmApplicationContactEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmApplicationId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmContactId { get; set; }
    }
    public class BcmApplicationContactFilterDto
    {
        [CustomRequired("This is Required")]
        public long? BcmApplicationId { get; set; } = null;
        public long? BcmContactId { get; set; } = null;
    }
}
