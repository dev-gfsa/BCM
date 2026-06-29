using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CR
{
    public class BcmTeamMemberDto
    {
        public long Id { get; set; }

        public long MemberId { get; set; }
        public long MemberPositionId { get; set; }
        public long MemberRoleId { get; set; }
        public string MemberResponsibility { get; set; }
        public long TeamId { get; set; }

        public bool IsDeleted { get; set; }
    }


    public class BcmTeamMemberAddDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long MemberId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long MemberPositionId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long MemberRoleId { get; set; }

        public string MemberResponsibility { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long TeamId { get; set; }

    }


    public class BcmTeamMemberEditDto
    {

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long MemberId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long MemberPositionId { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]

        public long MemberRoleId { get; set; }

        public string MemberResponsibility { get; set; }

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long TeamId { get; set; }

    }

    public class BcmTeamMemberFilterDto
    {

        public long MemberId { get; set; } = 0;
        public long MemberPositionId { get; set; } = 0;
        public long MemberRoleId { get; set; } = 0;

        public string MemberResponsibility { get; set; } = "";
        public long TeamId { get; set; } = 0;

    }
}
