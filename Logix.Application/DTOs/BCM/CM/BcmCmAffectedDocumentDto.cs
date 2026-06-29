using System.ComponentModel.DataAnnotations;

namespace Logix.Application.DTOs.BCM.CM
{
    public class BcmCmAffectedDocumentDto
    {
        public long Id { get; set; }

        public long? BcmDocumentBy { get; set; }
        public string? Remark { get; set; }
        public long? ChgRequestId { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class BcmCmAffectedDocumentAddDto
    {
        public long? Id { get; set; }

        public long? BcmDocumentBy { get; set; }
        public string? Remark { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ChgRequestId { get; set; }

    }

    public class AffectedDocumentAddDto
    {
        public long? BcmDocumentBy { get; set; }
        public string? Remark { get; set; }


    }
    public class BcmCmAffectedDocumentEditDto
    {
        [Required]
        [Range(1, Int64.MaxValue)]
        public long Id { get; set; }

        public long? BcmDocumentBy { get; set; }
        public string? Remark { get; set; }
        [Required]
        [Range(1, Int64.MaxValue)]
        public long? ChgRequestId { get; set; }
    }

    public class BcmCmAffectedDocumentFilterDto
    {


        public long? BcmDocumentBy { get; set; } = 0;
        public string? Document { get; set; } = "";

        public string? Remark { get; set; } = "";
        public long? ChgRequestId { get; set; } = 0;

    }
}
