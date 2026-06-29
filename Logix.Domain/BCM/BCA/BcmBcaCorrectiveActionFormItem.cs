using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.BCA
{
    [Table("BCM_BCA_CorrectiveActionFormItems")]
    public partial class BcmBcaCorrectiveActionFormItem
    {
        [Key]
        public long Id { get; set; }

        [Column("CAFormId")]
        public long? CaformId { get; set; }

        public string? ActionItem { get; set; }

        public long? PersonResponsible { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? Deadline { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
