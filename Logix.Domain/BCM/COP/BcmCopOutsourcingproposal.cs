using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.OCP
{
    [Table("BCM_COP_Outsourcingproposal")]
    public partial class BcmCopOutsourcingproposal
    {
        [Key]
        public long Id { get; set; }

        public string? ProposalName { get; set; }

        public string? Description { get; set; }

        public long? DepartmentId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
