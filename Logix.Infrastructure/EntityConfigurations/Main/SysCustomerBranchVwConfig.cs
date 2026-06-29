using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysCustomerBranchVwConfig : IEntityTypeConfiguration<SysCustomerBranchVw>
    {
        public void Configure(EntityTypeBuilder<SysCustomerBranchVw> entity)
        {
            entity.ToView("Sys_Customer_Branch_VW");
        }
    }
}
