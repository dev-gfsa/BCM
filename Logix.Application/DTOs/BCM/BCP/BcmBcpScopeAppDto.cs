using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_ScopeApp")]
    public partial class BcmBcpScopeAppDto
    {
        public long Id { get; set; }

        [Column("scopeAppId")]
        public long? ScopeAppId { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpScopeAppEditDto
    {
        public long Id { get; set; }

        [Column("scopeAppId")]
        public long? ScopeAppId { get; set; }

        public long? PlanId { get; set; }
    }
    public partial class BcmBcpScopeAppFilterDto
    {
        public long Id { get; set; }

        [Column("scopeAppId")]
        public long? ScopeAppId { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
