using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysCustomerFilesVwConfig : IEntityTypeConfiguration<SysCustomerFilesVw>
    {
        public void Configure(EntityTypeBuilder<SysCustomerFilesVw> entity)
        {
            entity.ToView("Sys_Customer_Files_VW");
        }
    }


}
