using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_InterestedPartiesTypes")]
    public partial class BcmRiskInterestedPartiesTypeDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmRiskInterestedPartiesTypeEditDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }
    }
    public partial class BcmRiskInterestedPartiesTypeFilterDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
