using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.WCP
{
    [Table("BCM_WCP_MediaCommunicationDuringCrises")]
    public partial class BcmWcpMediaCommunicationDuringCrises
    {
        [Key]
        public long Id { get; set; }

        public long MediaAgencyId { get; set; }

        public string? ContactPerson { get; set; }

        public long? PressReleaseTypeId { get; set; }

        public string? PressReleaseTemplate { get; set; }

        public long? CommSpokeManId { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? TimeofCommunication { get; set; }

        public string? CommunicationSummry { get; set; }

        public string? QuestionsNotAnswered { get; set; }

        [Column("AssurancesOnReverting ")]
        public string? AssurancesOnReverting { get; set; }

        [Column("WCPlanId")]
        public long WcplanId { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
