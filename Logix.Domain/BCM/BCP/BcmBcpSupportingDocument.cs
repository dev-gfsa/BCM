using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_SupportingDocuments")]
    public partial class BcmBcpSupportingDocument : BaseTraceEntity //BcmBcpSupportingDocument 
    {
        public long? BcmDocumentId { get; set; } //BcmDocument
        public long? BcmBcpRecoveryActivityStepId { get; set; } //BcmBcpRecoveryActivityStep

        public virtual BcmDocument? BcmDocument { get; set; }
        public virtual BcmBcpRecoveryActivityStep? BcmBcpRecoveryActivityStep { get; set; }
    }
}
