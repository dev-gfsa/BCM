using Logix.Domain.BCM.Main;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Seeding
{
    static class Seeding_BCM_CMP_LookupCategory
    {
        public static void Seeding(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BcmLookupCategory>().HasData(
                new BcmLookupCategory
                {
                    Id = 60,
                    Name = "Crises State",
                    Description = "Crises State",
                    System = 3,
                    CreatedBy = 1,
                    IsDeleted = false,
                },

                new BcmLookupCategory
                {
                    Id = 61,
                    Name = "Plan Type",
                    Description = "Plan Type",
                    System = 3,
                    CreatedBy = 1,
                    IsDeleted = false,
                });

            modelBuilder.Entity<BcmLookupData>().HasData(
            #region Crises Statu
                new BcmLookupData
                {
                    Id = 161,
                    Name = "New",
                    Description = "New",
                    IsActive = true,
                    BcmLookupCategoryId = 60,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 162,
                    Name = "Active",
                    Description = "Active",
                    IsActive = true,
                    BcmLookupCategoryId = 60,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                 new BcmLookupData
                 {
                     Id = 163,
                     Name = "resolved",
                     Description = "resolved",
                     IsActive = true,
                     BcmLookupCategoryId = 60,
                     CreatedBy = 1,
                     IsDeleted = false,
                 },
            #endregion

            #region Plan Type
                new BcmLookupData
                {
                    Id = 164,
                    Name = "BCP",
                    Description = "BCP",
                    IsActive = true,
                    BcmLookupCategoryId = 61,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 165,
                    Name = "Function",
                    Description = "Function",
                    IsActive = true,
                    BcmLookupCategoryId = 61,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 166,
                    Name = "Reponses",
                    Description = "Reponses",
                    IsActive = true,
                    BcmLookupCategoryId = 61,
                    CreatedBy = 1,
                    IsDeleted = false,
                });
            #endregion
        }
    }
}
