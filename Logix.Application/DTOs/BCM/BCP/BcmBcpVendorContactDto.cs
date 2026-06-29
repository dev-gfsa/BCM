using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.BCP
{
    [Table("BCM_BCP_VendorContact")]
    public partial class BcmBcpVendorContactDto
    {
        public long Id { get; set; }

        public long? VendorId { get; set; }

        public string? Remark { get; set; }

        public long? PlanId { get; set; }
        public bool? IsDeleted { get; set; }
    }
    public partial class BcmBcpVendorContactEditDto
    {
        public long Id { get; set; }

        public long? VendorId { get; set; }

        public string? Remark { get; set; }

        public long? PlanId { get; set; }
    }
    public partial class BcmBcpVendorContactFilterDto
    {


        public long? VendorId { get; set; } = 0;

        public string? Remark { get; set; }

        public long? PlanId { get; set; }= 0;
       
    }

}
