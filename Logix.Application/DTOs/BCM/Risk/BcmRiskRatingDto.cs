using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_Rating")]
    public partial class BcmRiskRatingDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? MakimumValue { get; set; }

        public long? MinimumValue { get; set; }

        public string? Description { get; set; }

        public string? Color { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmRiskRatingEditDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? MakimumValue { get; set; }

        public long? MinimumValue { get; set; }

        public string? Description { get; set; }

        public string? Color { get; set; }
    }
    public partial class BcmRiskRatingFilterDto
    {
        public long? Id { get; set; }

        public string? Name { get; set; }

        public long? MakimumValue { get; set; }

        public long? MinimumValue { get; set; }

        public string? Description { get; set; }

        public string? Color { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
