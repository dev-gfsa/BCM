using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmApplicationDocumentDto //ApplicationDocument
    {
        public long? Id { get; set; }

        public long? BcmApplicationId { get; set; }
        public long? BcmDocumentId { get; set; }
        public bool? IsDeleted { get; set; } = false;

        public BcmDocumentDto? BcmDocument { get; set; } = null;
        public BcmApplicationDto? BcmApplication { get; set; } = null;
    }

    public class BcmApplicationDocumentAddDto
    {
        public long? Id { get; private set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long BcmApplicationId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDocumentId { get; set; }
    }

    public class BcmApplicationDocumentEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmApplicationId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDocumentId { get; set; }
    }
    public class BcmApplicationDocumentFilterDto
    {
        [CustomRequired("This is Required")]
        public long? BcmApplicationId { get; set; } = null;
        public long? BcmDocumentId { get; set; } = null;
    }
}
