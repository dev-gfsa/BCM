using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Logix.Domain.BCM.WCP
{
    [Table("BCM_WCP_EmployeeCommunicationDuringCrises")]
    public partial class BcmWcpEmployeeCommunicationDuringCrises
    {
        [Key]
        public long Id { get; set; }

        public long? EmpId { get; set; }

        public string? PhoneMsg { get; set; }

        public long? CommunicationStateId { get; set; }

        public string? PhoneRemark { get; set; }

        public string? EmailMsg { get; set; }

        public string? EmailRemark { get; set; }

        [Column("SMSMsg")]
        public string? Smsmsg { get; set; }

        [Column("SMSRemark")]
        public string? Smsremark { get; set; }

        [Column("IMSMsg")]
        public string? Imsmsg { get; set; }

        [Column("IMSRemark")]
        public string? Imsremark { get; set; }

        public string? HomeAddressRemark { get; set; }

        public string? MediaRemark { get; set; }

        public long? PhoneCommResponsibleId { get; set; }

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
