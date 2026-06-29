using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.WA
{
    [Table("Wa_direct_message")]
    public partial class WaDirectMessage
    {
        [Key]
        public long Id { get; set; }
        [Column("recipientPhoneNumber")]
        public string? RecipientPhoneNumber { get; set; }

        [Column("message")]
        public string? Message { get; set; }
        [Column("fileURl")]
        public string? FileURl { get; set; }

        [Column("isActive")]
        public bool IsActive { get; set; }
        [Column("isDeleted")]
        public bool IsDeleted { get; set; }
    }
}
