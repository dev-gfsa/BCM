using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCA
{
    public partial class BcmBcaCorrectiveActionFormItemDto
    {
        public long Id { get; set; }

        [Column("CAFormId")]
        public long? CaformId { get; set; }

        public string? ActionItem { get; set; }

        public long? PersonResponsible { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? Deadline { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcaCorrectiveActionFormItemEditDto
    {
        public long Id { get; set; }

        [Column("CAFormId")]
        public long? CaformId { get; set; }

        public string? ActionItem { get; set; }

        public long? PersonResponsible { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? Deadline { get; set; }
    }
    public partial class BcmBcaCorrectiveActionFormItemFilterDto
    {
        public long Id { get; set; }

        [Column("CAFormId")]
        public long? CaformId { get; set; }

        public string? ActionItem { get; set; }

        public long? PersonResponsible { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? Deadline { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
