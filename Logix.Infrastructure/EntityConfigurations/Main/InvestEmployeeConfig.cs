using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class InvestEmployeeConfig : IEntityTypeConfiguration<InvestEmployee>
    {
        public void Configure(EntityTypeBuilder<InvestEmployee> entity)
        {
            //entity.ToTable("INVEST_Employee", tb =>
            //{
            //    tb.HasTrigger("INVEST_Employee_Log_Ins");
            //    tb.HasTrigger("INVEST_Employee_Log_upd");
            //});

            entity.Property(e => e.DeptId).HasDefaultValueSql("((0))");
            entity.Property(e => e.DirectDeposit).HasDefaultValueSql("((0))");
            entity.Property(e => e.ExcludeAttend).HasDefaultValueSql("((0))");
            entity.Property(e => e.HaveBankLoan).HasDefaultValueSql("((0))");
            entity.Property(e => e.IsDeleted).HasDefaultValueSql("((0))");
            entity.Property(e => e.IsSub).HasDefaultValueSql("((0))");
            entity.Property(e => e.Isdel).HasDefaultValueSql("((0))");
            entity.Property(e => e.Location).HasDefaultValueSql("((0))");
            entity.Property(e => e.ParentId).HasDefaultValueSql("((0))");
            entity.Property(e => e.StopSalary).HasDefaultValueSql("((0))");
        }
    }
}
