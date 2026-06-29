using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_RelatedProcess")]
    public partial class BcmRiskRelatedProcessDto
    {
        public long Id { get; set; }

        public long? Processid { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmRiskRelatedProcessEditDto
    {
        public long Id { get; set; }

        public long? Processid { get; set; }

        public long? Risksid { get; set; }
    }
    public partial class BcmRiskRelatedProcessFilterDto
    {
        public long Id { get; set; }

        public long? Processid { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
