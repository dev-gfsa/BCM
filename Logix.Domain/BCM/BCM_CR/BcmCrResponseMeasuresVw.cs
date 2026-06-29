using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;


namespace Logix.Domain.BCM.BCM_CR
{
    [Keyless]
    public partial class BcmCrResponseMeasuresVw
    {
        public long Id { get; set; }
        [Unicode(false)]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        [Column("Pre_Procedure")]
        public string? PreProcedure { get; set; }
        [Column("During_Procedure")]
        public string? DuringProcedure { get; set; }
        [Column("After_Procedure")]
        public string? AfterProcedure { get; set; }
        [Column("CRPlanId")]
        public long CrplanId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
        [Column("Name_CRPlan")]
        [Unicode(false)]
        public string? NameCrplan { get; set; }
    }
}
