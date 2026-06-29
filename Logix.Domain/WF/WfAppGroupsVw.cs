using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.WF;

[Keyless]
public partial class WfAppGroupsVw
{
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

    public long? CreatedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? CreatedOn { get; set; }

    public long? ModifiedBy { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? ModifiedOn { get; set; }

    public bool? IsDeleted { get; set; }

    [Column("System_Name")]
    [StringLength(50)]
    public string? SystemName { get; set; }

    [Column("System_Name2")]
    [StringLength(50)]
    public string? SystemName2 { get; set; }

    [StringLength(2500)]
    public string? Code { get; set; }
}
