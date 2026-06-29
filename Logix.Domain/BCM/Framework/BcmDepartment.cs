using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;
using Logix.Domain.BCM.Main;

namespace Logix.Domain.BCM.Framework
{
    [Table("BCM_Departments")]
    public partial class BcmDepartment : BaseTraceEntity //Department 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public long? ParentId { get; set; }
        public long? BcmLocationId { get; set; } //Location
        public virtual BcmDepartment? Parent { get; set; }
        public virtual BcmLocation? BcmLocation { get; set; }
    }
}
