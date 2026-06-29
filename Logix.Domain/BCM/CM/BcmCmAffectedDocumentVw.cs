using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CM
{
    [Keyless]
    public partial class BcmCmAffectedDocumentVw
    {
        public long Id { get; set; }
        [Column("BCM_DocumentBy")]
        public long? BcmDocumentBy { get; set; }
        public string? Document { get; set; }
        public string? Remark { get; set; }
        public long? ChgRequestId { get; set; }
        public bool IsDeleted { get; set; }
        public string? URL { get; set; }
    }
}
