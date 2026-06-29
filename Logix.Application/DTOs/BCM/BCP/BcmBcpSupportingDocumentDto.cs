using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Framework;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BCP
{
    public class BcmBcpSupportingDocumentDto //BcpSupportingDocument
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public long? BcmDocumentId { get; set; }
        public long? BcmBcpRecoveryActivityStepId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmDocumentDto? BcmDocument { get; set; }
        public BcmBcpRecoveryActivityStepDto? BcmBcpRecoveryActivityStep { get; set; }
    }

    public class BcmBcpSupportingDocumentAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpRecoveryActivityStepId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDocumentId { get; set; }
    }

    public class BcmBcpSupportingDocumentEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpRecoveryActivityStepId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmDocumentId { get; set; }
    }

    public class BcmBcpSupportingDocumentFilterDto
    {
        public long? BcmDocumentId { get; set; } = null;
        public long? BcmBcpRecoveryActivityStepId { get; set; } = null;
    }
}
