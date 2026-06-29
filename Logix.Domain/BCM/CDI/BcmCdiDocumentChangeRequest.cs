using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CDI
{
    [Table("BCM_CDI_DocumentChangeRequest")]
    public partial class BcmCdiDocumentChangeRequest
    {
        [Key]
        public long Id { get; set; }
        public long? DocId { get; set; }
        public long? ProposerId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? PropoaslDate { get; set; }
        public long? DesignationId { get; set; }
        public long? DepartmentId { get; set; }
        public long? VerifiedById { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? VerificationDate { get; set; }
        public long? ApprovedById { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ApprovalDate { get; set; }
        [Unicode(false)]
        public string? ChangeSuggested { get; set; }
        [Unicode(false)]
        public string? ChangeJustification { get; set; }
        public long? EffectedDocumentsId { get; set; }
        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }

    }
}
