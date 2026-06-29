using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.WH
{
    public partial class WhInventoriesDetaileDto
    {
        [Column("ID")]
        public long Id { get; set; }

        [Column("ID_M")]
        public long? IdM { get; set; }

        [Column("Item_ID")]
        public long? ItemId { get; set; }

        [Column("Unit_ID")]
        public long? UnitId { get; set; }

        [Column("Qty_Current", TypeName = "decimal(18, 3)")]
        public decimal? QtyCurrent { get; set; }

        [Column("Qty_Real", TypeName = "decimal(18, 3)")]
        public decimal? QtyReal { get; set; }

        [Column(TypeName = "decimal(18, 3)")]
        public decimal? Deficit { get; set; }

        [Column(TypeName = "decimal(18, 3)")]
        public decimal? Increase { get; set; }

        public string? Note { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }

        [Column("Unit_Cost", TypeName = "decimal(18, 2)")]
        public decimal? UnitCost { get; set; }

        [Column("Total_Cost", TypeName = "decimal(18, 2)")]
        public decimal? TotalCost { get; set; }
    }
    public partial class WhInventoriesDetaileEditDto
    {
        [Column("ID")]
        public long Id { get; set; }

        [Column("ID_M")]
        public long? IdM { get; set; }

        [Column("Item_ID")]
        public long? ItemId { get; set; }

        [Column("Unit_ID")]
        public long? UnitId { get; set; }

        [Column("Qty_Current", TypeName = "decimal(18, 3)")]
        public decimal? QtyCurrent { get; set; }

        [Column("Qty_Real", TypeName = "decimal(18, 3)")]
        public decimal? QtyReal { get; set; }

        [Column(TypeName = "decimal(18, 3)")]
        public decimal? Deficit { get; set; }

        [Column(TypeName = "decimal(18, 3)")]
        public decimal? Increase { get; set; }

        public string? Note { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }

        [Column("Unit_Cost", TypeName = "decimal(18, 2)")]
        public decimal? UnitCost { get; set; }

        [Column("Total_Cost", TypeName = "decimal(18, 2)")]
        public decimal? TotalCost { get; set; }
    }
    public partial class WhInventoriesDetaileFilterDto
    {
        [Column("ID")]
        public long Id { get; set; }

        [Column("ID_M")]
        public long? IdM { get; set; }

        [Column("Item_ID")]
        public long? ItemId { get; set; }

        [Column("Unit_ID")]
        public long? UnitId { get; set; }

        [Column("Qty_Current", TypeName = "decimal(18, 3)")]
        public decimal? QtyCurrent { get; set; }

        [Column("Qty_Real", TypeName = "decimal(18, 3)")]
        public decimal? QtyReal { get; set; }

        [Column(TypeName = "decimal(18, 3)")]
        public decimal? Deficit { get; set; }

        [Column(TypeName = "decimal(18, 3)")]
        public decimal? Increase { get; set; }

        public string? Note { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }

        [Column("Unit_Cost", TypeName = "decimal(18, 2)")]
        public decimal? UnitCost { get; set; }

        [Column("Total_Cost", TypeName = "decimal(18, 2)")]
        public decimal? TotalCost { get; set; }
    }

}
