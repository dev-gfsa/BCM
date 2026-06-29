using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfAppGroupsVwConfig : IEntityTypeConfiguration<WfAppGroupsVw>
    {
        public void Configure(EntityTypeBuilder<WfAppGroupsVw> entity)
        {
            entity.ToView("WF_App_Groups_VW");
        }
    }

}

