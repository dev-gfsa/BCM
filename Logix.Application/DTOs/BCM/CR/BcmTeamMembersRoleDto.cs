using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.BCM.CR
{
    public class BcmTeamMembersRoleDto
    {
        public long Id { get; set; }

        public string Name { get; set; }
        public string? Description { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmTeamMembersRoleAddDto
    {
        [CustomRequired("This is Required")]
        public string Name { get; set; }

        public string? Description { get; set; }

    }


    public class BcmTeamMembersRoleEditDto
    {
        [CustomRequired("This is Required")]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        [CustomRequired("This is Required")]
        public string Name { get; set; }

        public string? Description { get; set; }


    }

    public class BcmTeamMembersRoleFilterDto
    {

        public string Name { get; set; } = "";

        public string? Description { get; set; } = "";

    }
}
