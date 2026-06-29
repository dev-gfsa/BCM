using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpCommunicationChannelsTargetAudianceTypeDto
    {
        public long Id { get; set; }
        public long? TargetAudianceTypeId { get; set; }
        public long? CommunicationChanneId { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmCmpCommunicationChannelsTargetAudianceTypeAddDto
    {
        public long? Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? TargetAudianceTypeId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? CommunicationChanneId { get; set; }

    }

    public class BcmCmpCommunicationChannelsTargetAudianceTypeEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? TargetAudianceTypeId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? CommunicationChanneId { get; set; }

    }

    public class BcmCmpCommunicationChannelsTargetAudianceTypeFilterDto
    {



        public long? TargetAudianceTypeId { get; set; } = 0;


        public long? CommunicationChanneId { get; set; } = 0;

    }


}
