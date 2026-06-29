using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Main
{
    [Table("BCM_ApplicationContacts")]
    public partial class BcmApplicationContact : BaseTraceEntity //ApplicationContact
    {
        public long? BcmApplicationId { get; set; } //Application
        public long? BcmContactId { get; set; } //Contact

        public virtual BcmContact? BcmContact { get; set; }
        public virtual BcmApplication? BcmApplication { get; set; }
    }
}
