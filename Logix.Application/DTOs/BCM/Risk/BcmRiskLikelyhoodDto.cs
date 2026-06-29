using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_Likelyhood")]
    public partial class BcmRiskLikelyhoodDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? Score { get; set; }

        public string? Color { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmRiskLikelyhoodEditDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? Score { get; set; }

        public string? Color { get; set; }
    }
    public partial class BcmRiskLikelyhoodFilterDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? Score { get; set; }

        public string? Color { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
