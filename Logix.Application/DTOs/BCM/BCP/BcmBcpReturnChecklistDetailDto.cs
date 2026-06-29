using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_ReturnChecklistDetails")]
    public partial class BcmBcpReturnChecklistDetailDto
    {
        public long Id { get; set; }

        public string? CheckListItemId { get; set; }

        public string? CheckListItemtext { get; set; }

        public long? CheckListItemValue { get; set; }

        public string? CheckListItemJustification { get; set; }

        public long? CheckListId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpReturnChecklistDetailEditDto
    {
        public long Id { get; set; }

        public string? CheckListItemId { get; set; }

        public string? CheckListItemtext { get; set; }

        public long? CheckListItemValue { get; set; }

        public string? CheckListItemJustification { get; set; }

        public long? CheckListId { get; set; }
    }
    public partial class BcmBcpReturnChecklistDetailFilterDto
    {
        public long? Id { get; set; }

        public string? CheckListItemId { get; set; }

        public string? CheckListItemtext { get; set; }

        public long? CheckListItemValue { get; set; }

        public string? CheckListItemJustification { get; set; }

        public long? CheckListId { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
