using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.MTX
{
    [Table("BCM_MTX_CallTree")]
    public partial class BcmMtxCallTree
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? CalltreeName { get; set; }

        [Unicode(false)]
        public string? CalltreeDescription { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
