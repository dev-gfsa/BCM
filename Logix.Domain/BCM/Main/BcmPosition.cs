using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_Positions")]
    public partial class BcmPosition : BaseTraceEntity //Position 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? ParentId { get; set; }
        public virtual BcmPosition? Parent { get; set; }
    }
}
