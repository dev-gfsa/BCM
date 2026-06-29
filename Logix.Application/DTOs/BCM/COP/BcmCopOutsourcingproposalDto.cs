using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.COP
{
    [Table("BCM_COP_Outsourcingproposal")]
    public partial class BcmCopOutsourcingproposalDto
    {
        public long Id { get; set; }

        public string? ProposalName { get; set; }

        public string? Description { get; set; }

        public long? DepartmentId { get; set; }
        public bool? IsDeleted { get; set; }
    }


    public partial class BcmCopOutsourcingproposalEditDto
    {
        public long Id { get; set; }

        public string? ProposalName { get; set; }

        public string? Description { get; set; }

        public long? DepartmentId { get; set; }
    }
    public partial class BcmCopOutsourcingproposalFilterDto
    {
        public string? ProposalName { get; set; }

        public string? Description { get; set; }

        public long? DepartmentId { get; set; }
    }

}
