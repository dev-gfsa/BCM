using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_ApplicationDocuments")]
    public partial class BcmApplicationDocument : BaseTraceEntity //ApplicationDocument
    {
        public long? BcmApplicationId { get; set; } //Application
        public long? BcmDocumentId { get; set; } //Document

        public virtual BcmDocument? BcmDocument { get; set; }
        public virtual BcmApplication? BcmApplication { get; set; }
    }
}
