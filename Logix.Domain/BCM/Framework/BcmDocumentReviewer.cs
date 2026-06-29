using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_DocumentReviewers")]
    public partial class BcmDocumentReviewer : BaseTraceEntity //BcmDocumentReviewer 
    {
        public long? BcmDocumentId { get; set; }//BcmDocument
        public long? BcmEmployeeId { get; set; }//BcmEmployee

        public virtual BcmDocument? BcmDocument { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }

    }
}
