using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.ITDRP
{

    [Keyless]
    public partial class BcmItdrDocumentsVw
    {
        public string? DocumentName { get; set; }

        public string? DocumentDescription { get; set; }

        public string? ExpiryDate { get; set; }

        public string? AccessPermission { get; set; }

        [Column("URL")]
        public string? Url { get; set; }
        public bool? IsDeleted { get; set; }

        [Column("ITDRPlanId")]
        public long? ItdrplanId { get; set; }

        public long? DocId { get; set; }
        public string? DocName { get; set; }

        public long Id { get; set; }
    }
}

