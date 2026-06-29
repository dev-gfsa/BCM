using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCP
{
    [Keyless]
    public partial class BcmBcpSupportingDocumentsVw
    {
        public long Id { get; set; }

        public long? BcmDocumentId { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? ExpiryDate { get; set; }

        public string? AccessPermission { get; set; }

        [Column("URL")]
        public string? Url { get; set; }

        public long? BcmBcpRecoveryActivityStepId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
