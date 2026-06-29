using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Keyless]
    public partial class BcmFrpReuqiredDocumentsVw
    {
        public long Id { get; set; }

        [Unicode(false)]
        public string? Description { get; set; }

        public long? DocId { get; set; }

        public string? DocName { get; set; }

        public string? ExpiryDate { get; set; }

        public string? AccessPermission { get; set; }

        [Column("URL")]
        public string? Url { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
