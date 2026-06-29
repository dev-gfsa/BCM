using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.IAP
{
    [Table("BCM_IAP_FunctionDepartment")]
    public partial class BcmIapFunctionDepartmentDto
    {
        public long Id { get; set; }

        public long? DepartmentId { get; set; }

        public long? FunctionId { get; set; }

        public bool? Type { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmIapFunctionDepartmentEditDto
    {
        public long Id { get; set; }

        public long? DepartmentId { get; set; }

        public long? FunctionId { get; set; }

        public bool? Type { get; set; }
    }
    public partial class BcmIapFunctionDepartmentFilterDto
    {

        public long? DepartmentId { get; set; }

        public long? FunctionId { get; set; }

        public bool? Type { get; set; }
    }

}
