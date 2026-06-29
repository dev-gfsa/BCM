using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Application.DTOs.BCM.FRP
{
    [Table("BCM_FRP_PreRequisite_Checklist")]
    public partial class BcmFrpPreRequisiteChecklistDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? Item { get; set; }

        public long? Status { get; set; }
        public string? Justification { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public bool? IsDeleted { get; set; }
    }

    public partial class BcmFrpPreRequisiteChecklistEditDto
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? Item { get; set; }

        public long? Status { get; set; }
        public string? Justification { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

    }
    public partial class BcmFrpPreRequisiteChecklistFilterDto
    {
        [Key]
        public long? Id { get; set; }

        [Unicode(false)]
        public string? Item { get; set; }

        public long? Status { get; set; }
        public string? Justification { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
