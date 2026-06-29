using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.WCP
{
    [Table("BCM_WCP_WCPlan")]
    public partial class BcmWcpWcplan
    {
        [Key]
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        public string? Objectives { get; set; }

        public string? Strategy { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
