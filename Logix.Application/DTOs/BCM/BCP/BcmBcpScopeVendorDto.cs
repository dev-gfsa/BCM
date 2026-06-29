using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_ScopeVendor")]
    public partial class BcmBcpScopeVendorDto
    {
        public long Id { get; set; }

        [Column("scopeVendorId")]
        public long? ScopeVendorId { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpScopeVendorEditDto
    {
        public long Id { get; set; }

        [Column("scopeVendorId")]
        public long? ScopeVendorId { get; set; }

        public long? PlanId { get; set; }
    }
    public partial class BcmBcpScopeVendorFilterDto
    {
       
        public long? ScopeVendorId { get; set; } = 0;

        public long? PlanId { get; set; } = 0;
       
    }

}
