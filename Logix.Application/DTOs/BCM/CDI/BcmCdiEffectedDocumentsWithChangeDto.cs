namespace Logix.Application.DTOs.BCM.CDI
{
    public class BcmCdiEffectedDocumentsWithChangeDto
    {
        public long Id { get; set; }
        public long? DocumentId { get; set; }
        public string? ChangeRequired { get; set; }
        public string? ChangeJustification { get; set; }
        public long? ChangeReqId { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmCdiEffectedDocumentsWithChangeAddDto
    {

        public long Id { get; set; }
        public long? DocumentId { get; set; }
        public string? ChangeRequired { get; set; }
        public string? ChangeJustification { get; set; }
        public long? ChangeReqId { get; set; }
        public bool? IsDeleted { get; set; }

    }


    public class BcmCdiEffectedDocumentsWithChangeEditDto
    {
        public long Id { get; set; }
        public long? DocumentId { get; set; }
        public string? ChangeRequired { get; set; }
        public string? ChangeJustification { get; set; }
        public long? ChangeReqId { get; set; }


    }

    public class BcmCdiEffectedDocumentsWithChangeFilterDto
    {

        public long Id { get; set; }
        public long? DocumentId { get; set; }
        public string? ChangeRequired { get; set; }
        public string? ChangeJustification { get; set; }
        public long? ChangeReqId { get; set; }

    }


}
