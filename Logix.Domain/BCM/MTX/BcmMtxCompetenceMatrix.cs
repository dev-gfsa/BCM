using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.MTX
{
    [Table("BCM_MTX_CompetenceMatrix")]
    public partial class BcmMtxCompetenceMatrix
    {
        [Key]
        public long Id { get; set; }

        public long? MatrixServiceId { get; set; }

        public string? PeopleHeadcount { get; set; }

        public string? PeopleSkillsRequired { get; set; }

        public string? Peopleknowledge { get; set; }

        public string? PeopleEducation { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
