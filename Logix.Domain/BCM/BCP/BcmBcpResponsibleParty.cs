using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_ResponsibleParties")]
    public partial class BcmBcpResponsibleParty
    {
        [Key]
        public long Id { get; set; }

        [Column("ResponsiblePartyTYpeId")]
        public long? ResponsiblePartyTypeId { get; set; }

        public long? ResponsiblePartyid { get; set; }

        public string? Remarks { get; set; }

        public long? StepId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
