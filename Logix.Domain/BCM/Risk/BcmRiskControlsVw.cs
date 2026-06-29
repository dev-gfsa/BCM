using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Risk
{
    [Keyless]
    public partial class BcmRiskControlsVw
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public string? Description { get; set; }

        [Column("owner")]
        public long? Owner { get; set; }

        public string? EmpName { get; set; }

        public string? EmpDescription { get; set; }

        public string? EmpEmail { get; set; }

        public string? EmpMobile { get; set; }

        public string? EmpAddress { get; set; }

        public long? ControlType { get; set; }

        public string? TypeName { get; set; }

        public long? Effectiveness { get; set; }

        public string? EffectivName { get; set; }
        public long? EffectivnessRate { get; set; }

        public long? ControlMethod { get; set; }

        public string? MethodName { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
