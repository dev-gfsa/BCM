using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.BIA
{
    [Table("BCM_BIA_BFOptionDetails")]
    public partial class BcmBiaBFOptionDetail : BaseTraceEntity //BcmBiaBFOptionDetail 
    {
        public string? Name { get; set; }
        public string? Answer { get; set; }
        public long? BcmBiaBFOptionId { get; set; } //BFOption
        public long? OptionListId { get; set; }

        public virtual BcmLookupData? OptionList { get; set; }
        public virtual BcmBiaBFOption? BcmBiaBFOption { get; set; }
    }
}
