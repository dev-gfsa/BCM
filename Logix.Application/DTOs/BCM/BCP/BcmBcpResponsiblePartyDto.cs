using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_ResponsibleParties")]
    public partial class BcmBcpResponsiblePartyDto
    {
        public long Id { get; set; }

        [Column("ResponsiblePartyTYpeId")]
        public long? ResponsiblePartyTypeId { get; set; }

        public long? ResponsiblePartyid { get; set; }

        public string? Remarks { get; set; }

        public long? StepId { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpResponsiblePartyEditDto
    {
        public long Id { get; set; }

        [Column("ResponsiblePartyTYpeId")]
        public long? ResponsiblePartyTypeId { get; set; }

        public long? ResponsiblePartyid { get; set; }

        public string? Remarks { get; set; }

        public long? StepId { get; set; }

    }
    public partial class BcmBcpResponsiblePartyFilterDto
    {
        public long Id { get; set; }

        [Column("ResponsiblePartyTYpeId")]
        public long? ResponsiblePartyTypeId { get; set; }

        public long? ResponsiblePartyid { get; set; }

        public string? Remarks { get; set; }

        public long? StepId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
