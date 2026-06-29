using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Table("BCM_FRP_RelatedFunctions")]
    public partial class BcmFrpRelatedFunction : BaseTraceEntity

    {
        [Key]
        public long Id { get; set; }
        public long FunctionId { get; set; }
        [Unicode(false)]
        public string Purpose { get; set; } = null!;
        public long KeyPerson { get; set; }
        public long Designation { get; set; }

        public long FunctionRPId { get; set; }

    }
}
