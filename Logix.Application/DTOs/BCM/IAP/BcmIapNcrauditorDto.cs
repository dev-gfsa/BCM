using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_NCRauditors")]
    public partial class BcmIapNcrauditorDto
    {
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        public long? AuditorId { get; set; }

        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapNcrauditorEditDto
    {
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        public long? AuditorId { get; set; }

    }
    public partial class BcmIapNcrauditorFilterDto
    {
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        public long? AuditorId { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
