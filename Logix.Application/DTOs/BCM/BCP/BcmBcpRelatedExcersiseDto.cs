using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_RelatedExcersise")]
    public partial class BcmBcpRelatedExcersiseDto
    {
        public long Id { get; set; }

        public long ExercisesPlanid { get; set; }

        public long? PlanId { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpRelatedExcersiseEditDto
    {
        public long Id { get; set; }

        public long ExercisesPlanid { get; set; }

        public long? PlanId { get; set; }

    }
    public partial class BcmBcpRelatedExcersiseFilterDto
    {


        public long ExercisesPlanid { get; set; } = 0;

        public long? PlanId { get; set; } = 0;

       
    }

}
