using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Application.DTOs.BCM.FRP
{
    [Table("BCM_FRP_ReuqiredDocuments")]
    public partial class BcmFrpReuqiredDocumentDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? Description { get; set; }

        public long? DocId { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmFrpReuqiredDocumentEditDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? Description { get; set; }

        public long? DocId { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
    }
    public partial class BcmFrpReuqiredDocumentFilterDto
    {
        [Key]
        public long? Id { get; set; }

        [Unicode(false)]
        public string? Description { get; set; }

        public long? DocId { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
