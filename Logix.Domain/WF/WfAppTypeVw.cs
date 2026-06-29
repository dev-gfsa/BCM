using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.WF;

[Keyless]
public partial class WfAppTypeVw
{
    [Column("ID")]
    public int Id { get; set; }

    [StringLength(250)]
    public string? Name { get; set; }

    [StringLength(250)]
    public string? Name2 { get; set; }

    [Column("URL")]
    public string? Url { get; set; }

    [Column("Group_Name")]
    [StringLength(2500)]
    public string? GroupName { get; set; }

    public long? CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedOn { get; set; }

    public long? ModifiedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ModifiedOn { get; set; }

    public bool? IsDeleted { get; set; }

    [Column("Group_ID")]
    public long? GroupId { get; set; }

    [Column("Sys_Group_ID")]
    public string? SysGroupId { get; set; }

    [Column("Not_Allow_Repeat_Request")]
    public bool? NotAllowRepeatRequest { get; set; }

    [Column("System_ID")]
    public long? SystemId { get; set; }

    [Column("Sys_Group_Query")]
    public string? SysGroupQuery { get; set; }
}
