using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.WF;

[Table("WF_App_Group")]
public partial class WfAppGroup : TraceEntity
{
    [Key]
    [Column("ID")]
    public long Id { get; set; }

    [StringLength(2500)]
    public string? Name { get; set; }

    [StringLength(2500)]
    public string? Name2 { get; set; }

    [Column("System_ID")]
    public long? SystemId { get; set; }

    [Column("Sort_No")]
    public int? SortNo { get; set; }

    [StringLength(2500)]
    public string? Code { get; set; }

    [StringLength(2500)]
    public string? Note { get; set; }
}
