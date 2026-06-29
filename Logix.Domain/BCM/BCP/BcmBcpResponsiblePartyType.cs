using System.ComponentModel.DataAnnotations.Schema;
using Logix.Domain.Base;

namespace Logix.Domain.BCM.BCP
{
    [Table("BCM_BCP_ResponsiblePartyTypes")]
    public partial class BcmBcpResponsiblePartyType : BaseTraceEntity //BcmBcpResponsiblePartyType 
    {
        public string? Name { get; set; }
        public string? Description { get; set; }

    }
}
