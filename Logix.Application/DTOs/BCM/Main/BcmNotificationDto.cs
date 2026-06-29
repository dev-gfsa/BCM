using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Main
{
    public class BcmNotificationDto
    {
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

    public class BcmNotificationAddDto
    {


        public long? UserId { get; set; }

        public string? MsgTxt { get; set; }

        public string? Url { get; set; }

        public long? ActivityLogId { get; set; }




    }

}
