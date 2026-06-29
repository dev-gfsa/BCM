using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCM_CR
{
    [Table("BCM_CR_PlanAddition_DocSources")]
    public partial class BcmCrPlanAdditionDocSource : BaseTraceEntity
    {
        [Key]
        public long Id { get; set; }
        [Unicode(false)]
        public string? Name { get; set; }
        [Column("Sources_file")]
        public string? SourcesFile { get; set; }
        [Column("CRPlanId")]
        public long CrplanId { get; set; }

    }
}
