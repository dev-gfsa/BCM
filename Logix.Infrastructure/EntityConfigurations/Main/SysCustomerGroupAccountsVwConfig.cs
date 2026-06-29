using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysCustomerGroupAccountsVwConfig : IEntityTypeConfiguration<SysCustomerGroupAccountsVw>
    {
        public void Configure(EntityTypeBuilder<SysCustomerGroupAccountsVw> entity)
        {
            entity.ToView("Sys_Customer_Group_Accounts_VW");
        }
    }
}
