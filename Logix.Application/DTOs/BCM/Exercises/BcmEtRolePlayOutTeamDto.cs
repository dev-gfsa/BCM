using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtRolePlayOutTeamDto
    {
        public long? Id { get; set; }
        public long? MemberId { get; set; }
        public long? Designationid { get; set; }
        public long? SimTestMethodId { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmEtRolePlayOutTeamAddDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long? MemberId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? Designationid { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; }

    }

    public class BcmEtRolePlayOutTeamEditDto
    {
        [Required, Range(1, Int64.MaxValue)]
        public long Id { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? MemberId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? Designationid { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; }

    }

    public class BcmEtRolePlayOutTeamFilterDto
    {

        public long? MemberId { get; set; } = 0;
        public string? Name { get; set; } = "";
        public long? Designationid { get; set; } = 0;
        public long? SimTestMethodId { get; set; } = 0;

    }
}
