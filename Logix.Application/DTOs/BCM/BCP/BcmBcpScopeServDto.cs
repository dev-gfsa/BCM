using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_ScopeServ")]
    public partial class BcmBcpScopeServDto
    {
        public long Id { get; set; }

        [Column("scopeServiceId")]
        public long? ScopeServiceId { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpScopeServEditDto
    {
        public long Id { get; set; }

        [Column("scopeServiceId")]
        public long? ScopeServiceId { get; set; }

        public long? PlanId { get; set; }
    }
    public partial class BcmBcpScopeServFilterDto
    {


        public long? ScopeServiceId { get; set; } = 0;

        public long? PlanId { get; set; } = 0;
       
    }

}
