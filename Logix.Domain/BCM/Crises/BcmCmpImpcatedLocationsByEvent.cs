using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_ImpcatedLocationsByEvent")]
    public partial class BcmCmpImpcatedLocationsByEvent
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }
        public long? Locationid { get; set; }
        public string? Description { get; set; }
        public long? CrisesEventId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
