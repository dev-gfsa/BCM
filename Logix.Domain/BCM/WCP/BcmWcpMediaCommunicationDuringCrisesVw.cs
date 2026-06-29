using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.WCP

{
    [Keyless]
    public partial class BcmWcpMediaCommunicationDuringCrisesVw
    {
        public long Id { get; set; }

        public long? MediaAgencyId { get; set; }

        public string? MediaAgenciName { get; set; } = null!;

        public string? ContactPerson { get; set; }

        public long? PressReleaseTypeId { get; set; }

        public string? PressName { get; set; } = null!;

        public string? PressReleaseTemplate { get; set; }

        public long? CommSpokeManId { get; set; }

        public string? PositionName { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? TimeofCommunication { get; set; }

        public string? CommunicationSummry { get; set; }

        public string? QuestionsNotAnswered { get; set; }

        [Column("AssurancesOnReverting ")]
        public string? AssurancesOnReverting { get; set; }

        [Column("WCPlanId")]
        public long? WcplanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
