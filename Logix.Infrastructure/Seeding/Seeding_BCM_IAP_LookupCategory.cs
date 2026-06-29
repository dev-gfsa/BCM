using Logix.Domain.BCM.Main;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Seeding
{
    static class Seeding_BCM_IAP_LookupCategory
    {
        public static void Seeding(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BcmLookupCategory>().HasData(
                new BcmLookupCategory
                {
                    Id = 55,
                    Name = "Internal Audit Status",
                    Description = "Internal Audit Status",
                    System = 3,
                    CreatedBy = 1,
                    IsDeleted = false,
                });

            modelBuilder.Entity<BcmLookupData>().HasData(
            #region Internal Audit Status
                new BcmLookupData
                {
                    Id = 1261,
                    Name = "Completed",
                    Description = "Completed",
                    IsActive = true,
                    BcmLookupCategoryId = 55,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 1622,
                    Name = "Partially",
                    Description = "Partially",
                    IsActive = true,
                    BcmLookupCategoryId = 55,
                    CreatedBy = 1,
                    IsDeleted = false,
                });
            #endregion
        }
    }
}
