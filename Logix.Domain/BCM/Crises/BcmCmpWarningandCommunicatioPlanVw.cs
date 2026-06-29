using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpWarningandCommunicatioPlanVw
    {
        public long Id { get; set; }
        [Column("WCPanId")]
        public long? WcpanId { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public string? Objectives { get; set; }
        public string? Strategy { get; set; }
        [Column("BcmCMPlanId")]
        public long? BcmCmplanId { get; set; }
        [Column("Plan_Name")]
        [StringLength(250)]
        public string PlanName { get; set; } = null!;
        [Column("Plan_Description")]
        public string? PlanDescription { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
