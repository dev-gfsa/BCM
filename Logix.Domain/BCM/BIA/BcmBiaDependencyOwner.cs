using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_DependencyOwners")]
    public partial class BcmBiaDependencyOwner : BaseTraceEntity //BcmBiaDependencyOwner 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? BcmBiaDependencyId { get; set; } //Dependency
        public virtual BcmBiaDependency? BcmBiaDependency { get; set; }
    }
}
