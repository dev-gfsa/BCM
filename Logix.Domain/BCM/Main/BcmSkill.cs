using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_Skills")]
    public partial class BcmSkill : BaseTraceEntity
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
    }
}
