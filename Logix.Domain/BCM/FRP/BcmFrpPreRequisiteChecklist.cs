using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.FRP
{
    [Table("BCM_FRP_PreRequisite_Checklist")]
    public partial class BcmFrpPreRequisiteChecklist
    {
        [Key]
        public long Id { get; set; }

        [Unicode(false)]
        public string? Item { get; set; }

        public long? Status { get; set; }
        public string? Justification { get; set; }

        [Column("FunctionRPId")]
        public long? FunctionRpid { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }



}
