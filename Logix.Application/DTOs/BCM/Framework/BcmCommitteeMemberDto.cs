using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Framework
{
    public class BcmCommitteeMemberDto //CommitteeMember
    {
        public long? Id { get; set; }
        public string? Role { get; set; }

        [CustomRequired("This is Required")]
        public long? BcmCommitteeId { get; set; }
        public long? BcmEmployeeId { get; set; }

        public bool? IsDeleted { get; set; } = false;
        public BcmCommitteeDto? BcmCommittee { get; set; } = null;
        public BcmEmployeeDto? BcmEmployee { get; set; } = null;

    }

    public class BcmCommitteeMemberAddDto
    {
        public long? Id { get; private set; }
        public string? Role { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }
    }

    public class BcmCommitteeMemberEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        public string? Role { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmCommitteeId { get; set; }
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long? BcmEmployeeId { get; set; }
    }

    public class BcmCommitteeMemberFilterDto
    {
        public string? Role { get; set; } = string.Empty;
        public long? BcmCommitteeId { get; set; } = null;
        public long? BcmEmployeeId { get; set; } = null;

    }
}
