using Logix.Domain.BCM.FRP;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Logix.Infrastructure.EntityConfigurations.BCM.FRP
{
    public class BcmFrpPreRequisiteChecklistVwConfig : IEntityTypeConfiguration<BcmFrpPreRequisiteChecklistVw>
    {
        public void Configure(EntityTypeBuilder<BcmFrpPreRequisiteChecklistVw> entity)
        {
            entity.ToView("BCM_FRP_PreRequisite_ChecklistVw");
        }
    }
}