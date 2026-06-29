using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.IAP
{
    [Keyless]
    public partial class BcmIapNonConfirmityCorrectiveActionsVw
    {
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        public string? ActionTitle { get; set; }

        public string? ActionDescription { get; set; }

        public long? ActonResponsibility { get; set; }

        public string? TargetDate { get; set; }

        public long? Status { get; set; }

        public string? CompletedOn { get; set; }

        public bool? IsDeleted { get; set; }

        public string? PositionName { get; set; }

        public string? PositionDescription { get; set; }
    }

}
