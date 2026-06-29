using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Logix.Domain.BCM.WCP
{
    [Table("BCM_WCP_CommunicationStructure")]
    public partial class BcmWcpCommunicationStructure
    {
        [Key]
        public long Id { get; set; }

        public long? InfoTypeId { get; set; }

        public long? CommEntityId { get; set; }

        public long? IsRequired { get; set; }

        [Column("WCPlanId")]
        public long? WcplanId { get; set; }

        public long? CreatedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? ModifiedOn { get; set; }

        public bool? IsDeleted { get; set; }
    }

}
