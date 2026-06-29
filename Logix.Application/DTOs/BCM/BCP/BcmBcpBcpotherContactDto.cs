using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_BCPOtherContact")]
    public partial class BcmBcpBcpotherContactDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Mobile { get; set; }

        public string? Landline { get; set; }

        public string? Email { get; set; }

        public string? Remark { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpBcpotherContactEditDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Mobile { get; set; }

        public string? Landline { get; set; }

        public string? Email { get; set; }

        public string? Remark { get; set; }

        public long? PlanId { get; set; }
    }
    public partial class BcmBcpBcpotherContactFilterDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Mobile { get; set; }

        public string? Landline { get; set; }

        public string? Email { get; set; }

        public string? Remark { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
