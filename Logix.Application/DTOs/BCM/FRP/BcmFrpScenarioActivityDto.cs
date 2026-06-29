using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Application.DTOs.BCM.FRP
{
    [Table("BCM_FRP_ScenarioActivities")]
    public partial class BcmFrpScenarioActivityDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? ScenarioActivity { get; set; }

        [Unicode(false)]
        public string? ActivityDeadline { get; set; }

        public long? RecoveryScenariosId { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmFrpScenarioActivityEditDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? ScenarioActivity { get; set; }

        [Unicode(false)]
        public string? ActivityDeadline { get; set; }

        public long? RecoveryScenariosId { get; set; }
    }
    public partial class BcmFrpScenarioActivityFilterDto
    {
        [Key]
        public long? Id { get; set; }

        [Unicode(false)]
        public string? ScenarioActivity { get; set; }

        [Unicode(false)]
        public string? ActivityDeadline { get; set; }

        public long? RecoveryScenariosId { get; set; }
        public bool? IsDeleted { get; set; }
    }
}

