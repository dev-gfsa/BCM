using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_Contacts")]
    public partial class BcmContact : BaseTraceEntity //Contact 
    {
        public string? Name { get; set; }
        public string? Mobile { get; set; }
        public string? Landline { get; set; }
        public string? Email { get; set; }
        public long? PositionId { get; set; }
        public long? BcmPositionId { get; set; }
        public long? Type { get; set; }
        public string? StartTime { get; set; }
        public string? EndTime { get; set; }
        public virtual BcmPosition? BcmPosition { get; set; }

    }
}
