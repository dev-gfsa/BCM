using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysDepartmentCatagoryConfig : IEntityTypeConfiguration<SysDepartmentCatagory>
    {
        public void Configure(EntityTypeBuilder<SysDepartmentCatagory> entity)
        {
            entity.Property(e => e.Id).ValueGeneratedNever();
        }
    }

}
