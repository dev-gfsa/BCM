using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;


namespace Logix.Domain.BCM.FRP
{
    [Table("BCM_FRP_ReuqiredDocuments")]
    public partial class BcmFrpReuqiredDocument
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? Description { get; set; } = null!;

        public long? DocId { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
