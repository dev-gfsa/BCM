using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.BCM_CR
{
    [Keyless]
    public partial class BcmCrPlanMapsVw
    {
        public long Id { get; set; }
        [Unicode(false)]
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        [Column("Map_file")]
        [Unicode(false)]
        public string? MapFile { get; set; }
        [Column("CRPlanId")]
        public long CrplanId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool IsDeleted { get; set; }
        [Column("Name_CRPLAN")]
        [Unicode(false)]
        public string? NameCrplan { get; set; }
    }
}
