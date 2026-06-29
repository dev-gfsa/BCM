using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.Crises
{
    public class BcmCmpCrisesEventTeamDto
    {



        public long Id { get; set; }
        public long? BcmTeamId { get; set; }
        public long? BcmCrisesEventId { get; set; }
       
        public bool? IsDeleted { get; set; }
        public string? Responsibility { get; set; }

       
        public long? MemberId { get; set; }

       
        public long? BcmTeamMembersRoleId { get; set; }
    }

    public class BcmCmpCrisesEventTeamAddDto
    {
        [CustomRequired]
        [Range(1, Int64.MaxValue)]
        public long? BcmCrisesEventId { get; set; }

        public string? Responsibility { get; set; }

        [Required]
        [Range(1, Int64.MaxValue)]
        public long? MemberId { get; set; }

        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmTeamMembersRoleId { get; set; }

    }

    public class BcmCmpCrisesEventTeamEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

       

        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmCrisesEventId { get; set; }
        public string? Responsibility { get; set; }

        [Required]
        [Range(1, Int64.MaxValue)]
        public long? MemberId { get; set; }

        [Required]
        [Range(1, Int64.MaxValue)]
        public long? BcmTeamMembersRoleId { get; set; }
    }

    public class BcmCmpCrisesEventTeamFliterDto
    {



        public long? BcmTeamId { get; set; } = 0;



        public long? BcmCrisesEventId { get; set; } = 0;

        public string? Responsibility { get; set; } = "";

        public string? Member { get; set; } = "";
        public long? MemberId { get; set; }=0;

        public long? BcmTeamMembersRoleId { get; set; } = 0;

    }
}
