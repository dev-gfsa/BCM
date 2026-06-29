using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Pro;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_ApplicationProActivities")]
    public partial class BcmApplicationProActivity : BaseTraceEntity //ApplicationProActivity
    {
        public long? BcmApplicationId { get; set; } //Application
        public long? BcmProActivityId { get; set; } //ProActivity

        public virtual BcmProActivity? BcmProActivity { get; set; }
        public virtual BcmApplication? BcmApplication { get; set; }
    }
}
