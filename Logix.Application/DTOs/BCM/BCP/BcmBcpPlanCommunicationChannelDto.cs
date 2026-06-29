using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.BCP
{
    public class BcmBcpPlanCommunicationChannelDto //BcpPlanCommunicationChannel
    {
        [CustomRequired("This is Required")]
        public long? Id { get; set; }
        public long? BcmBcpPlanId { get; set; }
        public long? BcmBcpCommunicationChannelTypeId { get; set; }

        public bool? IsDeleted { get; set; }
        public BcmBcpPlanDto? BcmBcpPlan { get; set; }
        public BcmBcpCommunicationChannelTypeDto? BcmBcpCommunicationChannelType { get; set; }
    }

    public class BcmBcpPlanCommunicationChannelAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpCommunicationChannelTypeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpPlanId { get; set; }
    }

    public class BcmBcpPlanCommunicationChannelEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpCommunicationChannelTypeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmBcpPlanId { get; set; }
    }

    public class BcmBcpPlanCommunicationChannelFilterDto
    {
        public long? BcmBcpPlanId { get; set; } = null;
        public long? BcmBcpCommunicationChannelTypeId { get; set; } = null;
    }
}
