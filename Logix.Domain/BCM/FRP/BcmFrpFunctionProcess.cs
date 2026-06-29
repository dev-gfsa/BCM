using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Table("BCM_FRP_FunctionProcess")]
    public partial class BcmFrpFunctionProcess : BaseTraceEntity
    {
        [Key]
        public long Id { get; set; }
        [Unicode(false)]
        public string Name { get; set; } = null!;
        [Unicode(false)]
        public string Details { get; set; } = null!;
        public string Frequency { get; set; } = null!;
        public long PrimaryPerson { get; set; }
        public long AlternativePersom { get; set; }
        [Column("FunctionRPId")]
        public long FunctionRPId { get; set; }

    }
}
