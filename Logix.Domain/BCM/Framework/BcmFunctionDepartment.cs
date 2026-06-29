using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_FunctionDepartments")]
    public partial class BcmFunctionDepartment : BaseTraceEntity //BcmFunctionDepartment 
    {
        public long? BcmDepartmentId { get; set; }//BcmDepartment
        public long? BcmFunctionId { get; set; }//BcmFunction

        public virtual BcmDepartment? BcmDepartment { get; set; }
        public virtual BcmFunction? BcmFunction { get; set; }

    }
}
