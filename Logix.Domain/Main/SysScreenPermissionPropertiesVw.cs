using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.Main;

[Keyless]
public partial class SysScreenPermissionPropertiesVw
{
    [Column("ID")]
    public long Id { get; set; }

    [Column("Property_ID")]
    public long? PropertyId { get; set; }

    public bool? Allow { get; set; }

    public string? Value { get; set; }

    [Column("User_ID")]
    public long? UserId { get; set; }

    public bool? IsDeleted { get; set; }

    [Column("Screen_ID")]
    public long? ScreenId { get; set; }

    [Column("Property_Name")]
    [StringLength(500)]
    public string? PropertyName { get; set; }
}
