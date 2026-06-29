using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfStepsTransactionsVwConfig : IEntityTypeConfiguration<WfStepsTransactionsVw>
    {
        public void Configure(EntityTypeBuilder<WfStepsTransactionsVw> entity)
        {
            entity.ToView("WF_Steps_Transactions_VW");

        }
    }

}

