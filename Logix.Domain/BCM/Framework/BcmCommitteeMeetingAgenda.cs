using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_CommitteeMeetingAgendas")]
    public partial class BcmCommitteeMeetingAgenda : BaseTraceEntity //BcmCommitteeMeetingAgenda 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }

        public long? BcmCommitteeMeetingId { get; set; }//BcmCommitteeMeeting
        public virtual BcmCommitteeMeeting? BcmCommitteeMeeting { get; set; }
    }
}
