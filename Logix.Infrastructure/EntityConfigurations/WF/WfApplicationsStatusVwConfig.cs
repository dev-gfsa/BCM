using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfApplicationsStatusVwConfig : IEntityTypeConfiguration<WfApplicationsStatusVw>
    {
        public void Configure(EntityTypeBuilder<WfApplicationsStatusVw> entity)
        {
            entity.ToView("WF_Applications_Status_VW");


        }
    }

}

