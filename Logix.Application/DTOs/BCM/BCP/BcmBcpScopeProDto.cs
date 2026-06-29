using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_ScopePro")]
    public partial class BcmBcpScopeProDto
    {
        public long Id { get; set; }

        [Column("scopeProId")]
        public long? ScopeProId { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpScopeProEditDto
    {
        public long Id { get; set; }

        [Column("scopeProId")]
        public long? ScopeProId { get; set; }

        public long? PlanId { get; set; }
    }
    public partial class BcmBcpScopeProFilterDto
    {
        public long Id { get; set; }

        [Column("scopeProId")]
        public long? ScopeProId { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
