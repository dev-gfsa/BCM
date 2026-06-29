using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.COP
{

    [Table("BCM_COP_ProposalParticularsDoc")]
    public partial class BcmCopProposalParticularsDocDto
    {
        public long Id { get; set; }

        public long? Docid { get; set; }

        public long? ProposalId { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmCopProposalParticularsDocEditDto
    {
        public long Id { get; set; }

        public long? Docid { get; set; }

        public long? ProposalId { get; set; }
    }
    public partial class BcmCopProposalParticularsDocFilterDto
    {
        public long? Docid { get; set; }

        public long? ProposalId { get; set; }
    }
}
