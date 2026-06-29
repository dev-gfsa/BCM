using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;


namespace Logix.Domain.BCM.BCM_CR
{
    [Table("BCM_CR_Impacts_LookUp")]
    public partial class BcmCrImpactsLookUp : BaseTraceEntity
    {
        [Key]
        public long Id { get; set; }
        public string Name { get; set; } = null!;
        public long Value { get; set; }

        [StringLength(255)]
        public string Color { get; set; } = null!;


    }




}
