using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.ATP
{

    [Table("BCM_ATP_Typeoftraining")]
    public partial class BcmAtpTypeoftrainingDto
    {
        public long Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmAtpTypeoftrainingEditDto
    {
        public long Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
    public partial class BcmAtpTypeoftrainingFilterDto
    {
        public long? Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
