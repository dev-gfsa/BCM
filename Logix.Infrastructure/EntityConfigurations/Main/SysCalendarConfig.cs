using Logix.Domain.Main;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Logix.Infrastructure.EntityConfigurations.Main
{
    public class SysCalendarConfig : IEntityTypeConfiguration<SysCalendar>
    {
        public void Configure(EntityTypeBuilder<SysCalendar> entity)
        {
        }
    }
}
