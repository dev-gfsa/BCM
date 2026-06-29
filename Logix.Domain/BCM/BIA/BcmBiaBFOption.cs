using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_BFOptions")]
    public partial class BcmBiaBFOption : BaseTraceEntity //BcmBiaBFOption 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? BcmBiaBFCategoryId { get; set; } //BFCategory
        public virtual BcmBiaBFCategory? BcmBiaBFCategory { get; set; }
    }
}
