using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class InvestBranchVwConfig : IEntityTypeConfiguration<InvestBranchVw>
    {
        public void Configure(EntityTypeBuilder<InvestBranchVw> entity)
        {
            entity.ToView("INVEST_BRANCH_VW");
        }
    }
}
