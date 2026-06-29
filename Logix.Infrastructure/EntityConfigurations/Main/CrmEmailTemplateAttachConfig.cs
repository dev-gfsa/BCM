using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class CrmEmailTemplateAttachConfig : IEntityTypeConfiguration<CrmEmailTemplateAttach>
    {
        public void Configure(EntityTypeBuilder<CrmEmailTemplateAttach> entity)
        {
            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getdate())");

        }
    }
}


