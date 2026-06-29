using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_ITServiceApps")]
    public partial class BcmITServiceApp : BaseTraceEntity //BcmITServiceApp 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
    }
}
