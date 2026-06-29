using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;
using Logix.Domain.BCM.Main;

namespace Logix.Application.DTOs.BCM.BIA
{
    public class BcmBiaBFOptionDetailDto //BiaBFOptionDetail
    {
        public long? Id { get; set; }

        //[CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Answer { get; set; }
        public long? BcmBiaBFOptionId { get; set; }
        public long? OptionListId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmBiaBFOptionDto? BcmBiaBFOption { get; set; }
        public BcmLookupData? OptionList { get; set; }
    }

    public class BcmBiaBFOptionDetailAddDto
    {
        public long? Id { get; private set; }

        //[CustomRequired("This is Required")]
        public string? Name { get; set; }

        [CustomRequired("This is Required")]
        public string? Answer { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaBFOptionId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? OptionListId { get; set; }
    }

    public class BcmBiaBFOptionDetailEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        //[CustomRequired("This is Required")]
        public string? Name { get; set; }

        [CustomRequired("This is Required")]
        public string? Answer { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBiaBFOptionId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? OptionListId { get; set; }
    }

    public class BcmBiaBFOptionDetailFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Answer { get; set; } = string.Empty;
        public long? BcmBiaBFOptionId { get; set; } = null;
        public long? OptionListId { get; set; } = null;
    }
}
