namespace Logix.Application.DTOs.BCM.CDI
{
    public class BcmCdiDocumentChangeRequestDto
    {
        public long Id { get; set; }
        public long? DocId { get; set; }
        public long? ProposerId { get; set; }
        public DateTime? PropoaslDate { get; set; }
        public long? DesignationId { get; set; }
        public long? DepartmentId { get; set; }
        public long? VerifiedById { get; set; }
        public DateTime? VerificationDate { get; set; }
        public long? ApprovedById { get; set; }
        public DateTime? ApprovalDate { get; set; }

        public string? ChangeSuggested { get; set; }

        public string? ChangeJustification { get; set; }
        public long? EffectedDocumentsId { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public class BcmCdiDocumentChangeRequestAddDto
    {

        public long? DocId { get; set; }
        public long? ProposerId { get; set; }
        public DateTime? PropoaslDate { get; set; }
        public long? DesignationId { get; set; }
        public long? DepartmentId { get; set; }
        public long? VerifiedById { get; set; }
        public DateTime? VerificationDate { get; set; }
        public long? ApprovedById { get; set; }
        public DateTime? ApprovalDate { get; set; }

        public string? ChangeSuggested { get; set; }

        public string? ChangeJustification { get; set; }
        public long? EffectedDocumentsId { get; set; }
        public bool? IsDeleted { get; set; }
    }


    public class BcmCdiDocumentChangeRequestEditDto
    {
        public long Id { get; set; }

        public long? DocId { get; set; }
        public long? ProposerId { get; set; }
        public DateTime? PropoaslDate { get; set; }
        public long? DesignationId { get; set; }
        public long? DepartmentId { get; set; }
        public long? VerifiedById { get; set; }
        public DateTime? VerificationDate { get; set; }
        public long? ApprovedById { get; set; }
        public DateTime? ApprovalDate { get; set; }

        public string? ChangeSuggested { get; set; }

        public string? ChangeJustification { get; set; }
        public long? EffectedDocumentsId { get; set; }


    }

    public class BcmCdiDocumentChangeRequestFilterDto
    {
        public long? DocId { get; set; }
        public long? ProposerId { get; set; }
        public DateTime? PropoaslDate { get; set; }
        public long? DesignationId { get; set; }
        public long? DepartmentId { get; set; }
        public long? VerifiedById { get; set; }
        public DateTime? VerificationDate { get; set; }
        public long? ApprovedById { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string? ChangeSuggested { get; set; }
        public string? ChangeJustification { get; set; }
        public long? EffectedDocumentsId { get; set; }

    }


}
