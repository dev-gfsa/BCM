using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfLookUpCatagoryConfig : IEntityTypeConfiguration<WfLookUpCatagory>
    {
        public void Configure(EntityTypeBuilder<WfLookUpCatagory> entity)
        {
            entity.Property(e => e.Isdel).HasDefaultValueSql("((0))");
        }
    }

}

