using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_ObjectiveMeasureDepartments")]
    public partial class BcmObjectiveMeasureDepartment : BaseTraceEntity //BcmObjectiveMeasureDepartment 
    {
        public long? BcmDepartmentId { get; set; }//BcmDepartment
        public long? BcmObjectiveMeasureId { get; set; }//BcmObjectiveMeasure

        public virtual BcmDepartment? BcmDepartment { get; set; }
        public virtual BcmObjectiveMeasure? BcmObjectiveMeasure { get; set; }

    }
}
