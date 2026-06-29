using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysDynamicAttributeDataTypeConfig : IEntityTypeConfiguration<SysDynamicAttributeDataType>
    {
        public void Configure(EntityTypeBuilder<SysDynamicAttributeDataType> entity)
        {
            entity.HasKey(e => e.Id).HasName("PK_Sys_DynamicAttributeDataTypes_1");
        }
    }
}
