using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_ApplicationDependencies")]
    public partial class BcmApplicationDependency : BaseTraceEntity //ApplicationDependency
    {
        public long? DependencyId { get; set; } //Application
        public long? BcmApplicationId { get; set; } //Application

        public virtual BcmApplication? Dependency { get; set; }
        public virtual BcmApplication? BcmApplication { get; set; }
    }
}
