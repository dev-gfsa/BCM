using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.COP
{
    [Table("BCM_COP_ProposalParticulars")]
    public partial class BcmCopProposalParticularDto
    {
        public long Id { get; set; }

        public string? Particular { get; set; }

        public long? Answer { get; set; }

        public string? Description { get; set; }

        public long? ProposalId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmCopProposalParticularEditDto
    {
        public long Id { get; set; }

        public string? Particular { get; set; }

        public long? Answer { get; set; }

        public string? Description { get; set; }

        public long? ProposalId { get; set; }
    }
    public partial class BcmCopProposalParticularFilterDto
    {
        public string? Particular { get; set; }

        public long? Answer { get; set; }

        public string? Description { get; set; }

        public long? ProposalId { get; set; }
    }

}
