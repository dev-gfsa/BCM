using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysTemplateVwConfig : IEntityTypeConfiguration<SysTemplateVw>
    {
        public void Configure(EntityTypeBuilder<SysTemplateVw> entity)
        {
            entity.ToView("Sys_Template_VW");
        }
    }
}
