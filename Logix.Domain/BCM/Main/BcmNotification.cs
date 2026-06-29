using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Main

{


    [Table("BCM_Notifications")]
    public partial class BcmNotification
    {
        [Key]
        public long Id { get; set; }

        public long? UserId { get; set; }

        public string? MsgTxt { get; set; }

        public bool? IsRead { get; set; }

        public DateTime? ReadDate { get; set; }

        public string? Url { get; set; }

        public long? ActivityLogId { get; set; }

        public long? TableId { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
    }

}