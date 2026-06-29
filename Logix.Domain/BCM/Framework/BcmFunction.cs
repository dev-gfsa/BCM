using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_Functions")]
    public partial class BcmFunction : BaseTraceEntity //BcmFunction 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Activity { get; set; }
    }
}
