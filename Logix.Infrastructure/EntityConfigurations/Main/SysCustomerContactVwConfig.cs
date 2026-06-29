using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysCustomerContactVwConfig : IEntityTypeConfiguration<SysCustomerContactVw>
    {
        public void Configure(EntityTypeBuilder<SysCustomerContactVw> entity)
        {
            entity.ToView("Sys_Customer_Contact_VW");
        }
    }


}
