using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_Internalauditors")]
    public partial class BcmIapInternalauditorDto
    {
        public long Id { get; set; }

        public long? AuditorId { get; set; }

        public long? Dep { get; set; }

        public long? Designation { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmIapInternalauditorEditDto
    {
        public long Id { get; set; }

        public long? AuditorId { get; set; }

        public long? Dep { get; set; }

        public long? Designation { get; set; }


    }
    public partial class BcmIapInternalauditorFilterDto
    {
        public long? Id { get; set; }

        public long? AuditorId { get; set; }

        public long? Dep { get; set; }

        public long? Designation { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
