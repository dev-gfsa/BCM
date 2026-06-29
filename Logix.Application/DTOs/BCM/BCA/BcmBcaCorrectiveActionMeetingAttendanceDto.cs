using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCA
{
    public partial class BcmBcaCorrectiveActionMeetingAttendanceDto
    {
        public long Id { get; set; }

        [Column("CAFormId")]
        public long? CaformId { get; set; }

        public long? EmpId { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmBcaCorrectiveActionMeetingAttendanceEditDto
    {
        public long Id { get; set; }

        [Column("CAFormId")]
        public long? CaformId { get; set; }

        public long? EmpId { get; set; }
    }

    public partial class BcmBcaCorrectiveActionMeetingAttendanceFilterDto
    {
        public long? Id { get; set; }

        [Column("CAFormId")]
        public long? CaformId { get; set; }

        public long? EmpId { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
