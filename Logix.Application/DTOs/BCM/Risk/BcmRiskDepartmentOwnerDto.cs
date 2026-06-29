using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_DepartmentOwner")]
    public partial class BcmRiskDepartmentOwnerDto
    {
        public long Id { get; set; }

        public long? DepartmentId { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmRiskDepartmentOwnerEditDto
    {
        public long Id { get; set; }

        public long? DepartmentId { get; set; }

        public long? Risksid { get; set; }
    }
    public partial class BcmRiskDepartmentOwnerFilterDto
    {
        public long Id { get; set; }

        public long? DepartmentId { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
