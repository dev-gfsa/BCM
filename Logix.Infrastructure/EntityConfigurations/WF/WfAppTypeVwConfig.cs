using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfAppTypeVwConfig : IEntityTypeConfiguration<WfAppTypeVw>
    {
        public void Configure(EntityTypeBuilder<WfAppTypeVw> entity)
        {
            entity.ToView("WF_App_Type_VW");
        }
    }

}

