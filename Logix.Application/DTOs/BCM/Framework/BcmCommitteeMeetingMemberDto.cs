using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmCommitteeMeetingMemberDto //CommitteeMeetingMember
    {
        public long? Id { get; set; }
        public string? Description { get; set; }

        public long? AttendanceTypeId { get; set; }
        [CustomRequired("This is Required")]
        public long? BcmCommitteeMeetingId { get; set; }
        public long? BcmEmployeeId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmLookupDataDto? AttendanceType { get; set; } = null;
        public BcmCommitteeMeetingDto? BcmCommitteeMeeting { get; set; } = null;
        public BcmEmployeeDto? BcmEmployee { get; set; } = null;

    }

    public class BcmCommitteeMeetingMemberAddDto
    {
        public long? Id { get; private set; }
        public string? Description { get; set; }
        public long? AttendanceTypeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeMeetingId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }
    }

    public class BcmCommitteeMeetingMemberEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        public string? Description { get; set; }
        public long? AttendanceTypeId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeMeetingId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }
    }

    public class BcmCommitteeMeetingMemberFilterDto
    {
        public string? Description { get; set; } = string.Empty;
        public long? AttendanceTypeId { get; set; } = null;
        public long? BcmCommitteeMeetingId { get; set; } = null;
        public long? BcmEmployeeId { get; set; } = null;

    }
}
