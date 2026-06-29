using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_Non_confirmity_RootCauses")]
    public partial class BcmIapNonConfirmityRootCauseDto
    {
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        [Column("description")]
        public string? Description { get; set; }



        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapNonConfirmityRootCauseEditDto
    {
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        [Column("description")]
        public string? Description { get; set; }
    }
    public partial class BcmIapNonConfirmityRootCauseFilterDto
    {
        public long Id { get; set; }

        [Column("NCRId")]
        public long? Ncrid { get; set; }

        [Column("description")]
        public string? Description { get; set; }



        public bool? IsDeleted { get; set; }
    }

}
