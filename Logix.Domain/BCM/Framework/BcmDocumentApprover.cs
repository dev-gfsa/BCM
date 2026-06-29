using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_DocumentApprovers")]
    public partial class BcmDocumentApprover : BaseTraceEntity //BcmDocumentApprover 
    {
        public long? BcmDocumentId { get; set; }//BcmDocument
        public long? BcmEmployeeId { get; set; }//BcmEmployee

        public virtual BcmDocument? BcmDocument { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }

    }
}
