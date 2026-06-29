using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.WF;

[Table("WF_APP_Type_Table")]
public partial class WfAppTypeTable : TraceEntity
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [StringLength(50)]
    public string? Name { get; set; }

}
