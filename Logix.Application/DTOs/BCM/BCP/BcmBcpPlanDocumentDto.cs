using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BCP
{
    public class BcmBcpPlanDocumentDto //BcpPlanDocument
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public long? BcmBcpPlanId { get; set; }
        public long? BcmDocumentId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmBcpPlanDto? BcmBcpPlan { get; set; }
        public BcmDocumentDto? BcmDocument { get; set; }
    }

    public class BcmBcpPlanDocumentAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDocumentId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpPlanId { get; set; }
    }

    public class BcmBcpPlanDocumentEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDocumentId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpPlanId { get; set; }
    }

    public class BcmBcpPlanDocumentFilterDto
    {
        public long? BcmBcpPlanId { get; set; } = null;
        public long? BcmDocumentId { get; set; } = null;
    }
}
