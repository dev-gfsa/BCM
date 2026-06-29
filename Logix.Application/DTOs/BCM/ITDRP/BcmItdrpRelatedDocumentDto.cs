namespace Logix.Application.DTOs.BCM.ITDRP
{
    public partial class BcmItdrpRelatedDocumentDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? DocId { get; set; }
        public string? DocName { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmItdrpRelatedDocumentEditDto
    {
        public long Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? DocId { get; set; }
        public string? DocName { get; set; }
    }
    public partial class BcmItdrpRelatedDocumentFilterDto
    {
        public long? Id { get; set; }
        public long? ItdrplanId { get; set; }
        public long? DocId { get; set; }
        public string? DocName { get; set; }
        public bool? IsDeleted { get; set; }
    }


}
