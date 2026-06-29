using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_ControlType")]
    public partial class BcmRiskControlTypeDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmRiskControlTypeEditDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }
    }
    public partial class BcmRiskControlTypeFilterDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
