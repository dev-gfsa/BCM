using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class BcmCmpPlanTeamVw
    {
        public long Id { get; set; }
        public long? BcmCmpPlanId { get; set; }
        [Column("Team_Name")]
        public string? TeamName { get; set; }
        public long? BcmTemId { get; set; }
        [Column("Plan_Name")]
        [StringLength(250)]
        public string? PlanName { get; set; }
        public string? Responsibilities { get; set; }
        public string? Description { get; set; }
        public long? TeamTypeId { get; set; }
        public string? Type { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
