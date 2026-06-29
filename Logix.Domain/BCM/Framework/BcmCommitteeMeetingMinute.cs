using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_CommitteeMeetingMinutes")]
    public partial class BcmCommitteeMeetingMinute : BaseTraceEntity //BcmCommitteeMeetingMinute 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }

        public long? BcmCommitteeMeetingId { get; set; }//BcmCommitteeMeeting
        public virtual BcmCommitteeMeeting? BcmCommitteeMeeting { get; set; }
    }
}
