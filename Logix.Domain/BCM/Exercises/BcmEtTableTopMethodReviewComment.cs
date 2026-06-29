using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Exercises
{
    [Table("BCM_ET_TableTopMethodReviewComment")]
    public partial class BcmEtTableTopMethodReviewComment
    {
        [Key]
        public long Id { get; set; }
        public long? BcmEmpid { get; set; }
        public long? Designation { get; set; }
        public string? Comment { get; set; }
        public string? Signatures { get; set; }
        public long? TopTestMethodId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
