using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.WH
{
    [Table("WH_Transactions_Type")]
    public partial class WhTransactionsType
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }

        [StringLength(50)]
        public string? Description { get; set; }

        [Column("Type_ID")]
        public int? TypeId { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }

        [Column("Genreate_T_Jounral")]
        public bool? GenreateTJounral { get; set; }

        [Column("Screen_ID")]
        public long? ScreenId { get; set; }
    }

}
