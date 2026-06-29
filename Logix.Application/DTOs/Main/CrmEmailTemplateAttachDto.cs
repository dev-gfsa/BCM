namespace Logix.Application.DTOs.Main
{
    public class CrmEmailTemplateAttachDto
    {

        public long Id { get; set; }
        public string? Name { get; set; }
        public string? FileUrl { get; set; }
        public long? TemplateId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }


        public bool IsDeleted { get; set; }
    }
    public class CrmEmailTemplateAttachEditDto
    {

        public long Id { get; set; }
        public string? Name { get; set; }
        public string? FileUrl { get; set; }
        public long? TemplateId { get; set; }

        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
    }
}
