using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_CommitteeMembers")]
    public partial class BcmCommitteeMember : BaseTraceEntity //BcmCommitteeMember 
    {
        public string? Role { get; set; }
        public long? BcmEmployeeId { get; set; }//BcmEmployee
        public long? BcmCommitteeId { get; set; }//BcmCommittee

        public virtual BcmCommittee? BcmCommittee { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }

    }
}
