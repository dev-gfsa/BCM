using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.WF
{
    [Table("WF_Steps_Notifications")]
    public partial class WfStepsNotification
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }
        [Column("Step_ID")]
        public long? StepId { get; set; }
        [Column("Type_ID")]
        public int? TypeId { get; set; }
        [Column("Groups_ID")]
        public string? GroupsId { get; set; }
        [Column("Users_ID")]
        public string? UsersId { get; set; }
        public string? Emails { get; set; }
        public string? Note { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        [Column("Sys_Message")]
        public string? SysMessage { get; set; }
        [Column("Email_Message")]
        public string? EmailMessage { get; set; }
        [Column("SMS_Message")]
        public string? SmsMessage { get; set; }
    }
}
