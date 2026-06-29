using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.Main
{
    [Table("Sys_Screen_Installed")]
    public partial class SysScreenInstalled : TraceEntity
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }
        [Column("Screen_ID")]
        public long? ScreenId { get; set; }
    }
}
