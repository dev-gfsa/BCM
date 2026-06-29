using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCM_CR
{
    [Table("BCM_CR_PlanRecomended_FirstAid")]
    public partial class BcmCrPlanRecomendedFirstAid : BaseTraceEntity
    {
        [Key]
        public long Id { get; set; }
        [Unicode(false)]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        [Column("CRPlanId")]
        public long CrplanId { get; set; }


    }

}