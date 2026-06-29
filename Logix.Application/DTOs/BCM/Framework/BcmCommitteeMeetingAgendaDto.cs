using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmCommitteeMeetingAgendaDto //CommitteeMeetingAgenda
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        public long? BcmCommitteeMeetingId { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public BcmCommitteeMeetingDto? BcmCommitteeMeeting { get; set; } = null;
    }

    public class BcmCommitteeMeetingAgendaAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeMeetingId { get; set; }
    }

    public class BcmCommitteeMeetingAgendaEditDto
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

    public class BcmCommitteeMeetingAgendaFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? Description { get; set; } = string.Empty;

        [CustomRequired("This is Required")]
        public long? BcmCommitteeMeetingId { get; set; } = null;
    }
}
