using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Exercises
{
    [Keyless]
    public partial class BcmEtControlActionTeamVw
    {
        public long Id { get; set; }
        public long? MemberId { get; set; }
        public string? Name { get; set; }
        public string? Designation { get; set; }
        public long? Designationid { get; set; }
        [Column("Scenario_Description")]
        public string? ScenarioDescription { get; set; }
        public long? SimTestMethodId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
