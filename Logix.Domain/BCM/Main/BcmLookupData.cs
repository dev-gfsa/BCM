using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_LookupData")]
    public class BcmLookupData : BaseTraceEntity
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool? IsActive { get; set; }
        public long? Value { get; set; }
        public long? BcmLookupCategoryId { get; set; }

        public string? Color { get; set; }

        public virtual BcmLookupCategory? BcmLookupCategory { get; set; }
    }
}
