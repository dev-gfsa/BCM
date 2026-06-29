using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;

namespace Logix.Domain.BCM.Pro
{
    [Table("BCM_Pro_ActivityPersonsInvolves")]
    public partial class BcmProActivityPersonsInvolve : BaseTraceEntity //BcmProActivityPersonsInvolve 
    {
        public long? BcmProActivityId { get; set; }//BcmProActivity
        public long? BcmEmployeeId { get; set; }//BcmEmployee

        public virtual BcmProActivity? BcmProActivity { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }
    }
}
