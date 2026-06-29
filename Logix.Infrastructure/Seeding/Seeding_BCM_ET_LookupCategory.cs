using Logix.Domain.BCM.Main;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Seeding
{
    static class Seeding_BCM_ET_LookupCategory
    {
        public static void Seeding(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BcmLookupCategory>().HasData(
                new BcmLookupCategory
                {
                    Id = 62,
                    Name = "Exercises State",
                    Description = "Exercises State",
                    System = 3,
                    CreatedBy = 1,
                    IsDeleted = false,
                },

                new BcmLookupCategory
                {
                    Id = 63,
                    Name = "Test Frequency",
                    Description = "Test Frequency",
                    System = 3,
                    CreatedBy = 1,
                    IsDeleted = false,
                });

            modelBuilder.Entity<BcmLookupData>().HasData(
            #region Exercises State
                new BcmLookupData
                {
                    Id = 167,
                    Name = "Pending",
                    Description = "Pending",
                    IsActive = true,
                    BcmLookupCategoryId = 62,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 168,
                    Name = "Completed",
                    Description = "Completed",
                    IsActive = true,
                    BcmLookupCategoryId = 62,
                    CreatedBy = 1,
                    IsDeleted = false,
                },

            #endregion

            #region Test Frequency
                new BcmLookupData
                {
                    Id = 169,
                    Name = "Half-Yearly",
                    Description = "Half-Yearly",
                    IsActive = true,
                    BcmLookupCategoryId = 63,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 170,
                    Name = "annually",
                    Description = "annually",
                    IsActive = true,
                    BcmLookupCategoryId = 63,
                    CreatedBy = 1,
                    IsDeleted = false,
                });
            #endregion
        }
    }
}
