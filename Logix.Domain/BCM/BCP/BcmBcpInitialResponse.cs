using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_InitialResponse")]
    public partial class BcmBcpInitialResponse
    {
        [Key]
        public long Id { get; set; }

        public string? StepActionName { get; set; }

        public string? StepActionDetails { get; set; }

        public long? TimeFrame { get; set; }

        public long? ActiveStep { get; set; }

        public long? PlanId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
