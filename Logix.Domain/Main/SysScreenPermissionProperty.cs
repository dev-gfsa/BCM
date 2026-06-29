using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.Main
{
    [Table("Sys_Screen_Permission_Properties")]
    public partial class SysScreenPermissionProperty
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }
        [Column("Property_ID")]
        public long? PropertyId { get; set; }
        public bool? Allow { get; set; }
        public string? Value { get; set; }
        [Column("User_ID")]
        public long? UserId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
