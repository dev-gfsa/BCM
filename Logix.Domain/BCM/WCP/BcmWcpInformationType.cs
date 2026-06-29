using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.WCP

{
    [Table("BCM_WCP_InformationType")]
    public partial class BcmWcpInformationType
    {
        [Key]
        public long Id { get; set; }

        [Column("Information_Type")]
        public string InformationType { get; set; } = null!;

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
