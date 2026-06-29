namespace Logix.Application.DTOs.Main
{
    public class SysNotificationDto
    {
        public long Id { get; set; }

        public long? UserId { get; set; }

        public string? MsgTxt { get; set; }

        public bool? IsRead { get; set; }

        public DateTime? ReadDate { get; set; }
        public long? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }

        public string? Url { get; set; }

        public long? ActivityLogId { get; set; }

        public long? TableId { get; set; }
    }
}
