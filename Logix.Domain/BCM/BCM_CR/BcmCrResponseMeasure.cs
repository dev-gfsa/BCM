using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Microsoft.EntityFrameworkCore;


namespace Logix.Domain.BCM.BCM_CR
{
    [Table("BCM_CR_Response_Measures")]
    public partial class BcmCrResponseMeasure : TraceEntity
    {
        [Key]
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

    }
}
