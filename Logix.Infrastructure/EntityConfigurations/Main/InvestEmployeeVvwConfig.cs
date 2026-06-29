using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class InvestEmployeeVvwConfig : IEntityTypeConfiguration<InvestEmployeeVvw>
    {
        public void Configure(EntityTypeBuilder<InvestEmployeeVvw> entity)
        {
            entity.ToView("INVEST_Employee_VVW");
        }
    }
}
