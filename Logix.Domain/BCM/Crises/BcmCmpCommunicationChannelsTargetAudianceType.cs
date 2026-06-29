using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.Crises
{
    [Table("BCM_CMP_CommunicationChannelsTargetAudianceTypes")]
    public partial class BcmCmpCommunicationChannelsTargetAudianceType
    {
        [Key]
        public long Id { get; set; }
        public long? TargetAudianceTypeId { get; set; }
        public long? CommunicationChanneId { get; set; }
        public long? CreatedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
    }
}
