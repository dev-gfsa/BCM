using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Keyless]
    public partial class BcmFrpScenarioActivitiesVw
    {
        public long Id { get; set; }
        [Column("Scenario_Activity")]
        [Unicode(false)]
        public string ScenarioActivity { get; set; } = null!;
        [Column("Activity_Deadline")]
        [Unicode(false)]
        public string ActivityDeadline { get; set; } = null!;
        public long RecoveryScenariosId { get; set; }
        public long CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
        [Column("Name_RecoveryScenarios")]
        [Unicode(false)]
        public string NameRecoveryScenarios { get; set; } = null!;
    }
}
