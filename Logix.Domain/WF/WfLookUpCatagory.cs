using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.WF;

[Table("WF_LookUp_Catagories")]
public partial class WfLookUpCatagory
{
    [Key]
    [Column("Catagories_ID")]
    public int CatagoriesId { get; set; }

    [Column("Catagories_Name")]
    [StringLength(250)]
    public string? CatagoriesName { get; set; }

    [Column("Catagories_name2")]
    [StringLength(250)]
    public string? CatagoriesName2 { get; set; }

    [Column("ISDEL")]
    public bool? Isdel { get; set; }

    [Column("USER_ID")]
    public long? UserId { get; set; }
}
