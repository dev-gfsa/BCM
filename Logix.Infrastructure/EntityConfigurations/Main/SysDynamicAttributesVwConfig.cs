using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysDynamicAttributesVwConfig : IEntityTypeConfiguration<SysDynamicAttributesVw>
    {
        public void Configure(EntityTypeBuilder<SysDynamicAttributesVw> entity)
        {
            entity.ToView("Sys_DynamicAttributes_VW");
        }
    }


}
