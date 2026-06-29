using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.CDI
{
    [Keyless]
    public partial class BcmCdiActionTakenbyQualityTeamVw
    {
        public long Id { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CommunicatedToAllConcernOn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? UploadedOnIntranetOn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? MasterListUpdatedOn { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DocumentVerifiedon { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? DateOfImplementation { get; set; }

        public long? ChangeReqId { get; set; }

        public long? ApprovedBy { get; set; }

        public string? PoName { get; set; }

        public string? PoDescription { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
