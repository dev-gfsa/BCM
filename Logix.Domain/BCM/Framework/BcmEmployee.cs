using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_Employees")]
    public partial class BcmEmployee : BaseTraceEntity //BcmEmployee 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public string? Address { get; set; }
        public long? BcmDepartmentId { get; set; } //BcmDepartment
        public virtual BcmDepartment? BcmDepartment { get; set; }
    }
}
