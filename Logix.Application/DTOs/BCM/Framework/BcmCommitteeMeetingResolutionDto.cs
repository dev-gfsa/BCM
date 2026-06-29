using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmCommitteeMeetingResolutionDto //CommitteeMeetingResolution
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }

        public long? BcmCommitteeMeetingTopicId { get; set; }
        public long? BcmCommitteeMeetingId { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public BcmCommitteeMeetingTopicDto? BcmCommitteeMeetingTopic { get; set; } = null;
        public BcmCommitteeMeetingDto? BcmCommitteeMeeting { get; set; } = null;
    }

    public class BcmCommitteeMeetingResolutionAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeMeetingTopicId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeMeetingId { get; set; }
    }

    public class BcmCommitteeMeetingResolutionEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeMeetingTopicId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeMeetingId { get; set; }
    }

    public class BcmCommitteeMeetingResolutionFilterDto
    {
        public string? Name { get; set; } = string.Empty;

        public long? BcmCommitteeMeetingTopicId { get; set; } = null;
        public long? BcmCommitteeMeetingId { get; set; } = null;
    }
}
