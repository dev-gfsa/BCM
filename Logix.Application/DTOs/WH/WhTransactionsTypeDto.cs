using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.WH
{
    public partial class WhTransactionsTypeDto
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }

        [StringLength(50)]
        public string? Description { get; set; }

        [Column("Type_ID")]
        public int? TypeId { get; set; }
        public bool? IsDeleted { get; set; }

        [Column("Genreate_T_Jounral")]
        public bool? GenreateTJounral { get; set; }

        [Column("Screen_ID")]
        public long? ScreenId { get; set; }
    }
    public partial class WhTransactionsTypeEditDto
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }

        [StringLength(50)]
        public string? Description { get; set; }

        [Column("Type_ID")]
        public int? TypeId { get; set; }

        [Column("Genreate_T_Jounral")]
        public bool? GenreateTJounral { get; set; }

        [Column("Screen_ID")]
        public long? ScreenId { get; set; }
    }
    public partial class WhTransactionsTypeFilterDto
    {
        [Key]
        [Column("ID")]
        public long? Id { get; set; }

        [StringLength(50)]
        public string? Description { get; set; }

        [Column("Type_ID")]
        public int? TypeId { get; set; }
        public bool? IsDeleted { get; set; }

        [Column("Genreate_T_Jounral")]
        public bool? GenreateTJounral { get; set; }

        [Column("Screen_ID")]
        public long? ScreenId { get; set; }
    }
}
