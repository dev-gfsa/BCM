using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysCustomerVwConfig : IEntityTypeConfiguration<SysCustomerVw>
    {
        public void Configure(EntityTypeBuilder<SysCustomerVw> entity)
        {
            entity.ToView("Sys_Customer_VW");
        }
    }


}
