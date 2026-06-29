using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_EmployeePositions")]
    public partial class BcmEmployeePosition : BaseTraceEntity //BcmEmployeePosition 
    {
        public long? BcmPositionId { get; set; }//BcmPosition
        public long? BcmPreviousPositionId { get; set; }//BcmPosition
        public long? BcmEmployeeId { get; set; }//BcmEmployee

        public virtual BcmPosition? BcmPosition { get; set; }
        public virtual BcmPosition? BcmPreviousPosition { get; set; }
        public virtual BcmEmployee? BcmEmployee { get; set; }

    }
}
