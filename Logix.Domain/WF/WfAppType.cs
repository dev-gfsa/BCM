using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.WF;

[Table("WF_App_Type")]
public partial class WfAppType : TraceEntity
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [StringLength(250)]
    public string? Name { get; set; }

    [Column("URL")]
    public string? Url { get; set; }

    [Column("Group_ID")]
    public long? GroupId { get; set; }

    [Column("Sys_Group_ID")]
    public string? SysGroupId { get; set; }

    [StringLength(250)]
    public string? Name2 { get; set; }

    [Column("Not_Allow_Repeat_Request")]
    public bool? NotAllowRepeatRequest { get; set; }

    [Column("Sys_Group_Query")]
    public string? SysGroupQuery { get; set; }
}
