using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Logix.Domain.WH
{
    [Table("WH_Units")]
    public partial class WhUnit
    {
        [Key]
        public long UnitId { get; set; }

        [StringLength(150)]
        public string? UnitName { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }

        [StringLength(150)]
        public string? UnitName2 { get; set; }
    }
}
