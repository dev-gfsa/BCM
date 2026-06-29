using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_ReturnChecklist")]
    public partial class BcmBcpReturnChecklistDto
    {
        public long Id { get; set; }

        public string? CheckListName { get; set; }

        public string? CheckListDescription { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpReturnChecklistEditDto
    {
        public long Id { get; set; }

        public string? CheckListName { get; set; }

        public string? CheckListDescription { get; set; }

        public long? PlanId { get; set; }
    }
    public partial class BcmBcpReturnChecklistFilterDto
    {
        public long? Id { get; set; }

        public string? CheckListName { get; set; }

        public string? CheckListDescription { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
