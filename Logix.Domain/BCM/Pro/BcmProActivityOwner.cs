using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;

namespace Logix.Domain.BCM.Pro
{
    [Table("BCM_Pro_ActivityOwners")]
    public partial class BcmProActivityOwner : BaseTraceEntity //BcmProActivityOwner 
    {
        public long? BcmProActivityId { get; set; }//BcmProActivity
        public long? BcmDepartmentId { get; set; }//BcmDepartment
        public long? BcmFunctionId { get; set; }//BcmFunction

        public virtual BcmProActivity? BcmProActivity { get; set; }
        public virtual BcmDepartment? BcmDepartment { get; set; }
        public virtual BcmFunction? BcmFunction { get; set; }

    }
}
