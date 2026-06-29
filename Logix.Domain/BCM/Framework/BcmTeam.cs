using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_Teams")]
    public partial class BcmTeam : BaseTraceEntity //BcmTeam 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Responsibilities { get; set; }

        public long? TeamTypeId { get; set; } //BcmLookupData
        public virtual BcmLookupData? TeamType { get; set; }

    }
}
