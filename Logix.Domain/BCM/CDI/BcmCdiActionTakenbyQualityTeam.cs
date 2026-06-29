using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Domain.BCM.CDI

{
    [Table("BCM_CDI_ActionTakenbyQualityTeam")]
    public partial class BcmCdiActionTakenbyQualityTeam
    {
        [Key]
        public long Id { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? DateOfImplementation { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? DocumentVerifiedon { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? MasterListUpdatedOn { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? UploadedOnIntranetOn { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? CommunicatedToAllConcernOn { get; set; }
        public long? ApprovedBy { get; set; }
        public long ChangeReqId { get; set; }
        public long? CreateBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreateOn { get; set; }

        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }


    }
}
