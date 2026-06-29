using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_CommitteeMeetingTopics")]
    public partial class BcmCommitteeMeetingTopic : BaseTraceEntity //BcmCommitteeMeetingTopic 
    {
        public string? Name { get; set; }
        public string? DateAndTime { get; set; }
        public string? State { get; set; }

        public long? BcmCommitteeMeetingAgendaId { get; set; }//BcmCommitteeMeetingAgenda
        public virtual BcmCommitteeMeetingAgenda? BcmCommitteeMeetingAgenda { get; set; }
    }
}
