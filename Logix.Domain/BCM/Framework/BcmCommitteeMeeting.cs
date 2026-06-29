using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_CommitteeMeetings")]
    public partial class BcmCommitteeMeeting : BaseTraceEntity //BcmCommitteeMeeting 
    {
        public string? Name { get; set; }
        public string? DateAndTime { get; set; }
        public string? Goal { get; set; }

        public long? BcmCommitteeId { get; set; }//BcmCommittee
        public virtual BcmCommittee? BcmCommittee { get; set; }

        public string EndDate { get; set; }
    }
}
