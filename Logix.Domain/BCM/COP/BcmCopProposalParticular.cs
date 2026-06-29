using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.COP
{
    [Table("BCM_COP_ProposalParticulars")]
    public partial class BcmCopProposalParticular
    {
        [Key]
        public long Id { get; set; }

        public string? Particular { get; set; }

        public long? Answer { get; set; }

        public string? Description { get; set; }

        public long? ProposalId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
