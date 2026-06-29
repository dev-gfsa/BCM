using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.Exercises
{
    public class BcmEtRecoveryTeamDto
    {
        public long Id { get; set; }
        public long? MemberId { get; set; }
        public long? Designationid { get; set; }
        public long? SimTestMethodId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmEtRecoveryTeamAddDto
    {

        [Required, Range(1, Int64.MaxValue)]
        public long? MemberId { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? Designationid { get; set; }
        [Required, Range(1, Int64.MaxValue)]
        public long? SimTestMethodId { get; set; }

    }

    public class BcmEtRecoveryTeamEditDto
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

    public class BcmEtRecoveryTeamFilterDto
    {
        public string? Name { get; set; } = "";
        public long? MemberId { get; set; } = 0;
        public long? Designationid { get; set; } = 0;
        public long? SimTestMethodId { get; set; } = 0;

    }
}
