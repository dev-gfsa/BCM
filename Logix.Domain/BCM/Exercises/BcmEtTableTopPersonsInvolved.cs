using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Excersise
{
    [Table("BCM_ET_TableTopPersonsInvolved")]
    public partial class BcmEtTableTopPersonsInvolved
    {
        [Key]
        public long Id { get; set; }
        public long? BcmPersonId { get; set; }
        public long? Designation { get; set; }
        public long? TopTestMethodId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
