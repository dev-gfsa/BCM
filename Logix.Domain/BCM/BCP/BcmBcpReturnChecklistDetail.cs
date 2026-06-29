using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_ReturnChecklistDetails")]
    public partial class BcmBcpReturnChecklistDetail
    {
        [Key]
        public long Id { get; set; }

        public string? CheckListItemId { get; set; }

        public string? CheckListItemtext { get; set; }

        public long? CheckListItemValue { get; set; }

        public string? CheckListItemJustification { get; set; }

        public long? CheckListId { get; set; }

        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
