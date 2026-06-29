using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Excersise
{
    [Table("BCM_ET_TableTopTestMethod")]
    public partial class BcmEtTableTopTestMethod
    {
        [Key]
        public long Id { get; set; }
        public string? FunctionTested { get; set; }
        public string? DateofTest { get; set; }
        public long? BcmLocationId { get; set; }
        public long? ProcessesTested { get; set; }
        public long? ExerciseId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
