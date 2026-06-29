using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_CommitteeMeetingResolutions")]
    public partial class BcmCommitteeMeetingResolution : BaseTraceEntity //BcmCommitteeMeetingResolution 
    {
        public string? Name { get; set; }

        public long? BcmCommitteeMeetingTopicId { get; set; }//BcmCommitteeMeetingTopic
        public long? BcmCommitteeMeetingId { get; set; }//BcmCommitteeMeeting
        public virtual BcmCommitteeMeetingTopic? BcmCommitteeMeetingTopic { get; set; }
        public virtual BcmCommitteeMeeting? BcmCommitteeMeeting { get; set; }
    }
}
