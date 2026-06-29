using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_Effectivness")]
    public partial class BcmRiskEffectivnessDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

		[Range(1, 100, ErrorMessage = "يجب أن تكون قيمة معدل الفعالية بين 1 و 100")]
		public long? EffectivnessRate { get; set; }
        public string? Color { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmRiskEffectivnessEditDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

		[Range(1, 100, ErrorMessage = "يجب أن تكون قيمة معدل الفعالية بين 1 و 100")]
		public long? EffectivnessRate { get; set; }

        public string? Color { get; set; }
    }
    public partial class BcmRiskEffectivnessFilterDto
    {
        public long? Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public long? EffectivnessRate { get; set; }

        public string? Color { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
