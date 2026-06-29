using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{
    [Table("BCM_ET_TableTopMethodDeficiencies")]
    public partial class BcmEtTableTopMethodDeficiency
    {
        [Key]
        public long Id { get; set; }
        public string? DeficiencyObservedText { get; set; }
        public string? ActionProposed { get; set; }
        public long? TopTestMethodId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
