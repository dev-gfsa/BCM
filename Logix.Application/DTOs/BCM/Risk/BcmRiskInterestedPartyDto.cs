using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.Risk
{
    [Table("BCM_Risk_InterestedParties")]
    public partial class BcmRiskInterestedPartyDto
    {
        public long Id { get; set; }

        public long? Partyid { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public partial class BcmRiskInterestedPartyEditDto
    {
        public long Id { get; set; }

        public long? Partyid { get; set; }

        public long? Risksid { get; set; }
    }
    public partial class BcmRiskInterestedPartyFilterDto
    {
        public long? Id { get; set; }

        public long? Partyid { get; set; }

        public long? Risksid { get; set; }
        public bool? IsDeleted { get; set; }
    }

}
