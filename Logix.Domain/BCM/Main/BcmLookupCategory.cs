using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_LookupCategories")]
    public class BcmLookupCategory : BaseTraceEntity
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? System { get; set; }
    }
}
