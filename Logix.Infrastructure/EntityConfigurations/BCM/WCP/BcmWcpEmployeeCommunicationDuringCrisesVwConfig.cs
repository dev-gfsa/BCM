using Logix.Domain.BCM.WCP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.WCP

{
    public class BcmWcpEmployeeCommunicationDuringCrisesVwConfig : IEntityTypeConfiguration<BcmWcpEmployeeCommunicationDuringCrisesVw> //BcmWcpEmployeeCommunicationDuringCrisesVw
    {
        public void Configure(EntityTypeBuilder<BcmWcpEmployeeCommunicationDuringCrisesVw> entity)
        {
            entity.ToView("BCM_WCP_EmployeeCommunicationDuringCrisesVw");
        }
    }
}