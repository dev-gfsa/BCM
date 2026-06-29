using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_ImpcatedProcessesByEvent")]
    public partial class BcmCmpImpcatedProcessesByEvent
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }
        public long? Processid { get; set; }
        public string? Description { get; set; }
        public long? CrisesEventId { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedBy { get; set; }
        public long? CreatedOn { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedBy { get; set; }
        public long? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
