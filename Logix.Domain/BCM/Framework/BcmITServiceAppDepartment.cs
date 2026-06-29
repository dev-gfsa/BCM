using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_ITServiceAppDepartments")]
    public partial class BcmITServiceAppDepartment : BaseTraceEntity //BcmITServiceAppDepartment 
    {
        public long? BcmDepartmentId { get; set; }//BcmDepartment
        public long? BcmITServiceAppId { get; set; }//BcmITServiceApp

        public virtual BcmDepartment? BcmDepartment { get; set; }
        public virtual BcmITServiceApp? BcmITServiceApp { get; set; }

    }
}
