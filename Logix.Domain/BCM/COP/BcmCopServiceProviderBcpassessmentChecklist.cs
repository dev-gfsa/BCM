using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.OCP
{
    [Table("BCM_COP_ServiceProviderBCPAssessmentChecklist")]
    public partial class BcmCopServiceProviderBcpassessmentChecklist
    {
        [Key]
        public long Id { get; set; }

        public string? QuestionText { get; set; }
        public long? ResponseAnswer { get; set; }

        public string? ReponseText { get; set; }

        public long? Chklistid { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
