using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_ContextCategory")]
    public partial class BcmRiskContextCategoryDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmRiskContextCategoryEditDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }
    }
    public partial class BcmRiskContextCategoryFilterDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
