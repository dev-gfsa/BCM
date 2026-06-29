using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.BCA
{
    [Table("BCM_BCA_CorrectiveActionMeetingAttendance")]
    public partial class BcmBcaCorrectiveActionMeetingAttendance
    {
        [Key]
        public long Id { get; set; }

        [Column("CAFormId")]
        public long? CaformId { get; set; }

        public long? EmpId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
