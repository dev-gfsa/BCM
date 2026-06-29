using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CDI
{
    [Keyless]
    public partial class BcmCdiDocumentChangeRequestVw
    {
        public long Id { get; set; }

        public long? DocId { get; set; }

        public string? DocumentNo { get; set; }

        public string? DocumentTitle { get; set; }

        public string? RevisionNo { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? EffectiveFrom { get; set; }

        public long? ProposerId { get; set; }

        public string? ProposerName { get; set; }

        public string? ProposerEmail { get; set; }

        public string? ProposerMobile { get; set; }

        public string? ProposerAddress { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? PropoaslDate { get; set; }

        public long? DesignationId { get; set; }

        public string? PosName { get; set; }

        public long? DepartmentId { get; set; }

        public string? DepName { get; set; }

        public long? VerifiedById { get; set; }

        public string? VerifierName { get; set; }

        public string? VerifierEmail { get; set; }

        public string? VerifierMobile { get; set; }

        public string? VerifierAddress { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? VerificationDate { get; set; }

        public long? ApprovedById { get; set; }

        public string? ApproverName { get; set; }

        public string? ApproverEmail { get; set; }

        public string? ApproverMobile { get; set; }

        public string? ApproverAddress { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }

        [Unicode(false)]
        public string? ChangeSuggested { get; set; }

        [Unicode(false)]
        public string? ChangeJustification { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
