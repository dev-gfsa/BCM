using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_Committees")]
    public partial class BcmCommittee : BaseTraceEntity //BcmCommittee 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Role { get; set; }
    }
}
