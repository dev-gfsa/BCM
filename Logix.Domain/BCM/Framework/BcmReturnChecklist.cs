using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_ReturnChecklists")]
    public partial class BcmReturnChecklist : BaseTraceEntity //BcmReturnChecklist 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? VerificationStatus { get; set; }
    }
}
