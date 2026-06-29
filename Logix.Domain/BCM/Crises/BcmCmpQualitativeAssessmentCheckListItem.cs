using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{

    [Table("BCM_CMP_QualitativeAssessmentCheckListItems")]
    public partial class BcmCmpQualitativeAssessmentCheckListItem
    {
        [Key]
        public long Id { get; set; }
        public string? Description { get; set; }
        [Column("listValue")]
        public string? ListValue { get; set; }
        public string? Comment { get; set; }
        public long? CheckListId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? Crisis { get; set; }
        public bool? Incident { get; set; }
    }
}
