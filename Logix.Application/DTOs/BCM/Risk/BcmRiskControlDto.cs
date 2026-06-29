using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_Controls")]
    public partial class BcmRiskControlDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        [Column("owner")]
        public long? Owner { get; set; }

        public long? ControlType { get; set; }

        public long? Effectiveness { get; set; }

        public long? ControlMethod { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmRiskControlEditDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        [Column("owner")]
        public long? Owner { get; set; }

        public long? ControlType { get; set; }

        public long? Effectiveness { get; set; }

        public long? ControlMethod { get; set; }
    }
    public partial class BcmRiskControlFilterDto
    {
        public long? Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        [Column("owner")]
        public long? Owner { get; set; }

        public long? ControlType { get; set; }

        public long? Effectiveness { get; set; }

        public long? ControlMethod { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
