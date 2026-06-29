using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Application.DTOs.BCM.MTX
{
    [Table("BCM_MTX_MasterDetails")]
    public partial class BcmMtxMasterDetailDto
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

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmMtxMasterDetailEditDto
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

    }
    public partial class BcmMtxMasterDetailFilterDto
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

        public bool? IsDeleted { get; set; }
    }
}
