using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmCommitteeMeetingTopicDto //CommitteeMeetingTopic
    {
        public long? Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? State { get; set; }

        public long? BcmCommitteeMeetingAgendaId { get; set; }
        public bool? IsDeleted { get; set; } = false;
        public BcmCommitteeMeetingAgendaDto? BcmCommitteeMeetingAgenda { get; set; } = null;
    }

    public class BcmCommitteeMeetingTopicAddDto
    {
        public long? Id { get; private set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? State { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeMeetingAgendaId { get; set; }
    }

    public class BcmCommitteeMeetingTopicEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string? Name { get; set; }
        public string? State { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeMeetingAgendaId { get; set; }
    }

    public class BcmCommitteeMeetingTopicFilterDto
    {
        public string? Name { get; set; } = string.Empty;
        public string? State { get; set; } = string.Empty;

        [CustomRequired("This is Required")]
        public long? BcmCommitteeMeetingAgendaId { get; set; } = null;
    }
}
