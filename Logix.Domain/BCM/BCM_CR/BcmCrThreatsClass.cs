using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BCM_CR
{
    [Table("BCM_CR_Threats_Classes")]
    public partial class BcmCrThreatsClass : BaseTraceEntity
    {
        [Key]
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }


    }
}
