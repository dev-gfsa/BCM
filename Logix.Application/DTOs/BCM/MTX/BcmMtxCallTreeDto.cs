using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Application.DTOs.BCM.MTX
{
    [Table("BCM_MTX_CallTree")]
    public partial class BcmMtxCallTreeDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? CalltreeName { get; set; }

        [Unicode(false)]
        public string? CalltreeDescription { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmMtxCallTreeEditDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? CalltreeName { get; set; }

        [Unicode(false)]
        public string? CalltreeDescription { get; set; }
    }
    public partial class BcmMtxCallTreeFilterDto
    {
        [Key]
        public long? Id { get; set; }

        [Unicode(false)]
        public string? CalltreeName { get; set; }

        [Unicode(false)]
        public string? CalltreeDescription { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
