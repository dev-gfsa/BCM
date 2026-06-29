using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_IndividualOwner")]
    public partial class BcmRiskIndividualOwnerDto
    {
        public long Id { get; set; }

        public long? EmpId { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmRiskIndividualOwnerEditDto
    {
        public long Id { get; set; }

        public long? EmpId { get; set; }

        public long? Risksid { get; set; }
    }
    public partial class BcmRiskIndividualOwnerFilterDto
    {
        public long? Id { get; set; }

        public long? EmpId { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
