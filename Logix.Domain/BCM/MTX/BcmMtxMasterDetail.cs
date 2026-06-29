using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.MTX
{
    [Table("BCM_MTX_MasterDetails")]
    public partial class BcmMtxMasterDetail
    {
        [Key]
        public long Id { get; set; }

        public long? CalltreeId { get; set; }

        public long? Department { get; set; }

        public long? Name { get; set; }

        public long? Designation { get; set; }

        [Unicode(false)]
        public string? Email { get; set; }

        [StringLength(20)]
        [Unicode(false)]
        public string? MobileNumber { get; set; }

        public long? PrimaryLocation { get; set; }

        [StringLength(20)]
        [Unicode(false)]
        public string? AlternateNumber { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
