using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.MTX
{
    [Table("BCM_MTX_CompetenceMatrix")]
    public partial class BcmMtxCompetenceMatrixDto
    {
        public long Id { get; set; }

        public long? MatrixServiceId { get; set; }

        public string? PeopleHeadcount { get; set; }

        public string? PeopleSkillsRequired { get; set; }

        public string? Peopleknowledge { get; set; }

        public string? PeopleEducation { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmMtxCompetenceMatrixEditDto
    {
        public long Id { get; set; }

        public long? MatrixServiceId { get; set; }

        public string? PeopleHeadcount { get; set; }

        public string? PeopleSkillsRequired { get; set; }

        public string? Peopleknowledge { get; set; }

        public string? PeopleEducation { get; set; }
    }
    public partial class BcmMtxCompetenceMatrixFilterDto
    {
        public long Id { get; set; }

        public long? MatrixServiceId { get; set; }

        public string? PeopleHeadcount { get; set; }

        public string? PeopleSkillsRequired { get; set; }

        public string? Peopleknowledge { get; set; }

        public string? PeopleEducation { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
