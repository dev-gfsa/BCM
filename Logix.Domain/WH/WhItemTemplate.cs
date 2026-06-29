using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.WH
{
    [Table("WH_Item_Template")]
    public partial class WhItemTemplate
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }

        [Column("T_ID")]
        public long? TId { get; set; }

        [Column("Item_Code")]
        [StringLength(50)]
        public string? ItemCode { get; set; }

        [Column("Item_Name")]
        [StringLength(50)]
        public string? ItemName { get; set; }

        [Column(TypeName = "decimal(18, 2)")]
        public decimal? Qty { get; set; }

        [Column("unit_ID")]
        public int? UnitId { get; set; }

        [Column("Price_Rate", TypeName = "decimal(18, 2)")]
        public decimal? PriceRate { get; set; }

        [Column("Cost_Rate", TypeName = "decimal(18, 2)")]
        public decimal? CostRate { get; set; }

        public string? Note { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }

        [Column("Cnt_Pices")]
        public int? CntPices { get; set; }

        [Column("Name_Pices")]
        [StringLength(50)]
        public string? NamePices { get; set; }

        [Column("unit_Pices_ID")]
        public int? UnitPicesId { get; set; }
    }

}
