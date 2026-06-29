using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfStepsVwConfig : IEntityTypeConfiguration<WfStepsVw>
    {
        public void Configure(EntityTypeBuilder<WfStepsVw> entity)
        {
            entity.ToView("WF_Steps_VW");


        }
    }

}

