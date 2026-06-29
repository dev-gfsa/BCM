using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCA
{
    [Keyless]
    public partial class BcmBcaCorrectiveActionMeetingAttendanceVw
    {
        public long Id { get; set; }

        [Column("CAFormId")]
        public long? CaformId { get; set; }

        public long? EmpId { get; set; }

        public bool? IsDeleted { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Email { get; set; }

        public string? Mobile { get; set; }

        public string? Address { get; set; }

        public string? FormSubject { get; set; }
    }
}
