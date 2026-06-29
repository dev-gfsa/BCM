using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.WCP
{
    [Table("BCM_WCP_RelatedPlans")]
    public class BcmWcpRelatedPlanDto
    {
        public long Id { get; set; }
        public long? RelatedPlanId { get; set; }

        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }
    }


    public class BcmWcpRelatedPlanAddDto
    {


        public long? RelatedPlanId { get; set; }

        public long? WcplanId { get; set; }


    }


    public class BcmWcpRelatedPlanEditDto

    {


        public long Id { get; set; }

        public long? RelatedPlanId { get; set; }

        public long? WcplanId { get; set; }



    }


    public class BcmWcpRelatedPlanFilterDto
    {

        public long? RelatedPlanId { get; set; }

        public long? WcplanId { get; set; }
    }


}
