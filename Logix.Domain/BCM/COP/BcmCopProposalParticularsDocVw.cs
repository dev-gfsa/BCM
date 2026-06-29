using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.COP
{
    [Keyless]
    public partial class BcmCopProposalParticularsDocVw
    {
        public long Id { get; set; }

        public long? Docid { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? ExpiryDate { get; set; }

        public string? AccessPermission { get; set; }

        [Column("URL")]
        public string? Url { get; set; }

        public long? ProposalId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
