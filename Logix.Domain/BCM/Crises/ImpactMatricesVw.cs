using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.Crises
{
    [Keyless]
    public partial class ImpactMatricesVw
    {
        [Column("LikelyHood_LookUp")]
        public string LikelyHoodLookUp { get; set; } = null!;
        [Column("LikelyHood_LookUp_Id")]
        public long LikelyHoodLookUpId { get; set; }
        [Column("LikelyHood_LookUp_Value")]
        public long LikelyHoodLookUpValue { get; set; }
        [Column("Impacts_LookUp")]
        public string ImpactsLookUp { get; set; } = null!;
        [Column("Impacts_LookUp_Id")]
        public long ImpactsLookUpId { get; set; }
        [Column("Impacts_LookUp_Value")]
        public long ImpactsLookUpValue { get; set; }
        public int? Nmber { get; set; }
        [StringLength(6)]
        [Unicode(false)]
        public string Color { get; set; } = null!;
    }
}
