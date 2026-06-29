using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CR
{
    public class BcmTeamContactDto
    {
        public long Id { get; set; }

        public long BcmteamId { get; set; }

        public long BcmteamMemberId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmTeamContactAddDto
    {

        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long BcmteamId { get; set; }


        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long BcmteamMemberId { get; set; }

    }


    public class BcmTeamContactEditDto
    {


        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }


        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long BcmteamId { get; set; }


        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long BcmteamMemberId { get; set; }


    }

    public class BcmTeamContactFilterDto
    {
        public long BcmteamId { get; set; }


        public long BcmteamMemberId { get; set; }

    }
}
