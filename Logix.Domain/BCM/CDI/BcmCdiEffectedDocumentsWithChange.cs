using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.CDI
{
    [Table("BCM_CDI_EffectedDocumentsWithChange")]
    public partial class BcmCdiEffectedDocumentsWithChange
    {
        [Key]
        public long Id { get; set; }
        public long? DocumentId { get; set; }
        public string? ChangeRequired { get; set; }
        public string? ChangeJustification { get; set; }
        public long? ChangeReqId { get; set; }
        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }


    }
}
