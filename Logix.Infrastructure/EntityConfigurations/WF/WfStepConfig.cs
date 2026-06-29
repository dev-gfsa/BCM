using Logix.Domain.WF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.WF
{
    public class WfStepConfig : IEntityTypeConfiguration<WfStep>
    {
        public void Configure(EntityTypeBuilder<WfStep> entity)
        {
            entity.Property(e => e.ChkBranch).HasDefaultValueSql("((0))");

            entity.Property(e => e.ChkBranchs).HasDefaultValueSql("((0))");

            entity.Property(e => e.ChkFacility).HasDefaultValueSql("((0))");

            entity.Property(e => e.ChkSignDecision).HasDefaultValueSql("((0))");

            entity.Property(e => e.CreatedOn).HasDefaultValueSql("(getutcdate())");

            entity.Property(e => e.DecisionsType).HasDefaultValueSql("((0))");

            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");

        }
    }

}

