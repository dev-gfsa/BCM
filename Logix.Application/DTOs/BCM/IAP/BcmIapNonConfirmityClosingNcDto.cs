using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_Non_confirmity_ClosingNC")]
    public partial class BcmIapNonConfirmityClosingNcDto
    {
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        public string? Description { get; set; }

        [Column("BCMManger")]
        public long? Bcmmanger { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapNonConfirmityClosingNcEditDto
    {
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        public string? Description { get; set; }

        [Column("BCMManger")]
        public long? Bcmmanger { get; set; }
    }
    public partial class BcmIapNonConfirmityClosingNcFilterDto
    {
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        public string? Description { get; set; }

        [Column("BCMManger")]
        public long? Bcmmanger { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
