using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.COP
{

    [Table("BCM_COP_OthersParticulars")]
    public partial class BcmCopOthersParticularDto
    {
        public long Id { get; set; }

        public string? Particulars { get; set; }

        public long? Answer { get; set; }

        public string? Description { get; set; }

        public long? ProposalId { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmCopOthersParticularEditDto
    {
        public long Id { get; set; }

        public string? Particulars { get; set; }

        public long? Answer { get; set; }

        public string? Description { get; set; }

        public long? ProposalId { get; set; }
    }
    public partial class BcmCopOthersParticularFilterDto
    {
        public string? Particulars { get; set; }

        public long? Answer { get; set; }

        public string? Description { get; set; }

        public long? ProposalId { get; set; }
    }

}
