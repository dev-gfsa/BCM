using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.Application.DTOs.BCM.WCP
{
    [Table("BCM_WCP_EmployeeCommunicationDuringCrises")]
    public class BcmWcpEmployeeCommunicationDuringCrisesDto
    {
        public long Id { get; set; }
        public long? EmpId { get; set; }
        public string? PhoneMsg { get; set; }
        public long? CommunicationStateId { get; set; }
        public string? PhoneRemark { get; set; }
        public string? EmailMsg { get; set; }
        public string? EmailRemark { get; set; }
        public string? Smsmsg { get; set; }
        public string? Smsremark { get; set; }
        public string? Imsmsg { get; set; }
        public string? Imsremark { get; set; }
        public string? HomeAddressRemark { get; set; }
        public string? MediaRemark { get; set; }
        public long? PhoneCommResponsibleId { get; set; }
        public long? WcplanId { get; set; }
        public bool? IsDeleted { get; set; }
    }

    public class BcmWcpEmployeeCommunicationDuringCrisesAddDto
    {
        public long? EmpId { get; set; }
        public string? PhoneMsg { get; set; }
        public long? CommunicationStateId { get; set; }
        public string? PhoneRemark { get; set; }
        public string? EmailMsg { get; set; }
        public string? EmailRemark { get; set; }
        public string? Smsmsg { get; set; }
        public string? Smsremark { get; set; }
        public string? Imsmsg { get; set; }
        public string? Imsremark { get; set; }
        public string? HomeAddressRemark { get; set; }
        public string? MediaRemark { get; set; }
        public long? PhoneCommResponsibleId { get; set; }
        public long? WcplanId { get; set; }
    }


    public class BcmWcpEmployeeCommunicationDuringCrisesEditDto

    {
        public long Id { get; set; }
        public long? EmpId { get; set; }
        public string? PhoneMsg { get; set; }
        public long? CommunicationStateId { get; set; }
        public string? PhoneRemark { get; set; }
        public string? EmailMsg { get; set; }
        public string? EmailRemark { get; set; }
        public string? Smsmsg { get; set; }
        public string? Smsremark { get; set; }
        public string? Imsmsg { get; set; }
        public string? Imsremark { get; set; }
        public string? HomeAddressRemark { get; set; }
        public string? MediaRemark { get; set; }
        public long? PhoneCommResponsibleId { get; set; }
        public long? WcplanId { get; set; }
    }

    public class BcmWcpEmployeeCommunicationDuringCrisesFilterDto
    {
        public string? PhoneMsg { get; set; }
        public string? PhoneRemark { get; set; }
        public string? EmailMsg { get; set; }
        public string? EmailRemark { get; set; }
        public string? Smsmsg { get; set; }
        public string? Smsremark { get; set; }
        public string? Imsmsg { get; set; }
        public string? Imsremark { get; set; }
        public string? HomeAddressRemark { get; set; }
        public string? MediaRemark { get; set; }
        public long? WcplanId { get; set; }
    }
}
