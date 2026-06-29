using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.WCP
{
    [Table("BCM_WCP_CommMapsFacts")]
    public partial class BcmWcpCommMapsFact
    {
        [Key]
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public long? CommMapId { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
