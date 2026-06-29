using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_AcceptanceType")]
    public partial class BcmRiskAcceptanceTypeDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmRiskAcceptanceTypeEditDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }
    }
    public partial class BcmRiskAcceptanceTypeFilterDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
