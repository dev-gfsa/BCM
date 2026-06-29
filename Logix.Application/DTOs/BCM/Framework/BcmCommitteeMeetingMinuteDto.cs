using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmCommitteeMeetingMinuteDto //CommitteeMeetingMinute
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        public long? BcmCommitteeMeetingId { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public BcmCommitteeMeetingDto? BcmCommitteeMeeting { get; set; } = null;
    }

    public class BcmCommitteeMeetingMinuteAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeMeetingId { get; set; }
    }

    public class BcmCommitteeMeetingMinuteEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeMeetingId { get; set; }
    }

    public class BcmCommitteeMeetingMinuteFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;

        [CustomRequired("This is Required")]
        public long? BcmCommitteeMeetingId { get; set; } = null;
    }
}
