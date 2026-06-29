using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_Scope")]
    public partial class BcmBcpScopeDto
    {
        public long Id { get; set; }

        public long? ScopeTypeId { get; set; }

        public long? RelatedScopeId { get; set; }

        public long? PlanId { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpScopeEditDto
    {
        public long Id { get; set; }

        public long? ScopeTypeId { get; set; }

        public long? RelatedScopeId { get; set; }

        public long? PlanId { get; set; }

    }
    public partial class BcmBcpScopeFilterDto
    {
        public long Id { get; set; }

        public long? ScopeTypeId { get; set; }

        public long? RelatedScopeId { get; set; }

        public long? PlanId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
