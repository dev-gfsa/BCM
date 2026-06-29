using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_Plans")]
    public partial class BcmPlans
    {
        [Key]
        public long Id { get; set; }

        public string? PlanName { get; set; }

        public string? PlanDescription { get; set; }

        public long? PlanTypeId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
