using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Table("BCM_FRP_ScenarioActivities")]
    public partial class BcmFrpScenarioActivity
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? ScenarioActivity { get; set; }

        [Unicode(false)]
        public string? ActivityDeadline { get; set; }

        public long? RecoveryScenariosId { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
