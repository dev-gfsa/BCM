using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{
    [Table("BCM_ET_CheckListItems")]
    public partial class BcmEtCheckListItem
    {
        [Key]
        public long Id { get; set; }
        public string? Item { get; set; }
        public int? ItemMet { get; set; }
        public string? Comment { get; set; }
        public long? ChlistExerciseMethodId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
