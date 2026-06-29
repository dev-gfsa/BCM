using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Framework;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_ApplicationDepartments")]
    public partial class BcmApplicationDepartment : BaseTraceEntity //ApplicationDepartment
    {
        public long? BcmApplicationId { get; set; } //Application
        public long? BcmDepartmentId { get; set; } //Department

        public virtual BcmDepartment? BcmDepartment { get; set; }
        public virtual BcmApplication? BcmApplication { get; set; }
    }
}
