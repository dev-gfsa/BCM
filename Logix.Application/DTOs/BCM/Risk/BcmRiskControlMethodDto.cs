using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_ControlMethod")]
    public partial class BcmRiskControlMethodDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public long? ControlValue { get; set; }

        public string? Color { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmRiskControlMethodEditDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public long? ControlValue { get; set; }

        public string? Color { get; set; }
    }
    public partial class BcmRiskControlMethodFilterDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public long? ControlValue { get; set; }

        public string? Color { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
