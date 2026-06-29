using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.WA
{
    [Table("Wa_template_message_value")]
    public partial class WaTemplateMessageValue : TraceEntity
    {
        [Key]
        public long Id { get; set; }
        [Column("message")]
        public string? Message { get; set; }

        [Column("Name")]
        public string? Name { get; set; }

        [Column("facility_id")]
        public long? FacilityId { get; set; }
        [Column("Wa_template_message_id")]
        public long? WaTemplateMessageId { get; set; }


        [Column("screen_id")]
        public long? ScreenId { get; set; }
        [Column("system_id")]
        public int? SystemId { get; set; }

        [Column("has_document")]
        public bool HasDocument { get; set; }

        [Column("isActive")]
        public bool IsActive { get; set; }
    }
}
