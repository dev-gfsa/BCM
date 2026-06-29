using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.WA
{
    [Table("Wa_template_message")]
    public partial class WaTemplateMessage
    {
        [Key]
        public long Id { get; set; }
        [Column("name")]
        public string? Name { get; set; }

        [Column("isActive")]
        public bool IsActive { get; set; }
        [Column("isDeleted")]
        public bool IsDeleted { get; set; }
    }
}
