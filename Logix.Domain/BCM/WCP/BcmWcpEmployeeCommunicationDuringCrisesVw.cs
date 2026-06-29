using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Logix.Domain.BCM.WCP

{
    [Keyless]
    public partial class BcmWcpEmployeeCommunicationDuringCrisesVw
    {
        public long Id { get; set; }

        public long? EmpId { get; set; }

        public string? EmployeeName { get; set; }

        public string? EmployeeEmail { get; set; }

        public string? EmployeeMobile { get; set; }

        public string? EmployeeAddress { get; set; }

        public string? PhoneMsg { get; set; }

        public long? CommunicationStateId { get; set; }

        public string? StateName { get; set; }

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

        public string? PositionName { get; set; }

        [Column("WCPlanId")]
        public long? WcplanId { get; set; }
    }

}
