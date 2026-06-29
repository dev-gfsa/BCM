using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Table("BCM_FRP_ResourcesRequired")]
    public partial class BcmFrpResourcesRequired
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? ResourcesAtRestarting { get; set; }

        [Unicode(false)]
        public string? ResourcesAtNormal { get; set; }

        public long? ResourceName { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
