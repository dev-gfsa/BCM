using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfApplicationsVwConfig : IEntityTypeConfiguration<WfApplicationsVw>
    {
        public void Configure(EntityTypeBuilder<WfApplicationsVw> entity)
        {
            entity.ToView("WF_Applications_VW");

        }
    }

}

