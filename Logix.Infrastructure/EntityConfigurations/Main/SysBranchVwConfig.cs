using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysBranchVwConfig : IEntityTypeConfiguration<SysBranchVw>
    {
        public void Configure(EntityTypeBuilder<SysBranchVw> entity)
        {
            entity.ToView("SYS_BRANCH_VW");
        }
    }


}
