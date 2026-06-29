using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfStatusVwConfig : IEntityTypeConfiguration<WfStatusVw>
    {
        public void Configure(EntityTypeBuilder<WfStatusVw> entity)
        {
            entity.ToView("WF_Status_VW");

            entity.Property(e => e.Id).ValueGeneratedOnAdd();

        }
    }

}

