using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_InternalBCMContact")]
    public partial class BcmBcpInternalBcmcontactDto
    {
        public long Id { get; set; }

        [Column("empid")]
        public long? Empid { get; set; }

        public string? Remark { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpInternalBcmcontactEditDto
    {
        public long Id { get; set; }

        [Column("empid")]
        public long? Empid { get; set; }

        public string? Remark { get; set; }

        public long? PlanId { get; set; }
    }
    public partial class BcmBcpInternalBcmcontactFilterDto
    {
        public long? Id { get; set; }

        [Column("empid")]
        public long? Empid { get; set; }

        public string? Remark { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
