using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.WA
{

    [Table("Wa_whatsapp_setting")]
    public partial class WaWhatsappSetting
    {
        [Key]
        public long Id { get; set; }
        [Column("business_id")]
        public string? BusinessId { get; set; }
        [Column("application_id")]
        public string? ApplicationId { get; set; }
        [Column("phone_number_id")]
        public string? PhoneNumberId { get; set; }
        [Column("phone_number")]
        public string? PhoneNumber { get; set; }
        [Column("access_token")]
        public string? AccessToken { get; set; }
        [Column("base_url")]
        public string? BaseUrl { get; set; }
        [Column("webhook_url")]
        public string? WebhookUrl { get; set; }
        [Column("webhook_verify_token")]
        public string? WebhookVerifyToken { get; set; }
        [Column("system_id")]
        public int? SystemId { get; set; }
        [Column("screen_id")]
        public long? ScreenId { get; set; }
        [Column("facility_id")]
        public long? FacilityId { get; set; }
        [Column("attribute1")]
        public string? Attribute1 { get; set; }
        [Column("attribute2")]
        public string? Attribute2 { get; set; }
        [Column("isActive")]
        public bool IsActive { get; set; }
        [Column("isDeleted")]
        public bool IsDeleted { get; set; }
    }
}
