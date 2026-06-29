using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_CommitteeMeetingMembers")]
    public partial class BcmCommitteeMeetingMember : BaseTraceEntity //BcmCommitteeMeetingMember 
    {
        public string? Description { get; set; }
        public long? AttendanceTypeId { get; set; } //BcmLookupData
        public long? BcmCommitteeMeetingId { get; set; }//BcmCommitteeMeeting
        public long? BcmEmployeeId { get; set; }//BcmEmployee

        public virtual BcmLookupData? AttendanceType { get; set; }
        public virtual BcmCommitteeMeeting? BcmCommitteeMeeting { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }

    }
}
