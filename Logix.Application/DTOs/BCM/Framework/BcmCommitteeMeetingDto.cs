using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmCommitteeMeetingDto //CommitteeMeeting
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? DateAndTime { get; set; }
        public string? EndDate { get; set; }
        public string? Goal { get; set; }

        public long? BcmCommitteeId { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public BcmCommitteeDto? BcmCommittee { get; set; } = null;
    }

    public class BcmCommitteeMeetingAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }


        public string? DateAndTime { get; set; }

        public string? EndDate { get; set; }
        public string? Goal { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeId { get; set; }
    }

    public class BcmCommitteeMeetingEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }


        public string? DateAndTime { get; set; }

        public string? EndDate { get; set; }
        public string? Goal { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeId { get; set; }
    }

    public class BcmCommitteeMeetingFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? DateAndTime { get; set; } = string.Empty;
        public string? Goal { get; set; } = string.Empty;
        public long? BcmCommitteeId { get; set; } = null;
        public string EndDate { get; set; }=string.Empty;
    }
}
