using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.COP
{
    [Table("BCM_COP_ServiceProviderBCPAssessmentChecklist")]
    public partial class BcmCopServiceProviderBcpassessmentChecklistDto
    {
        public long Id { get; set; }

        public string? QuestionText { get; set; }
        public long? ResponseAnswer { get; set; }

        public string? ReponseText { get; set; }

        public long? Chklistid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmCopServiceProviderBcpassessmentChecklistEditDto
    {
        public long Id { get; set; }

        public string? QuestionText { get; set; }
        public long? ResponseAnswer { get; set; }

        public string? ReponseText { get; set; }

        public long? Chklistid { get; set; }
    }
    public partial class BcmCopServiceProviderBcpassessmentChecklistFilterDto
    {
        public long? Id { get; set; }
        public string? QuestionText { get; set; }
        public long? ResponseAnswer { get; set; }

        public string? ReponseText { get; set; }

        public long? Chklistid { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
