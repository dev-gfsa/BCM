using Logix.Domain.BCM.Main;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Seeding
{
    public static class Seeding_BCM_Pro_BIA_LookupCategory
    {
        public static void Seeding(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BcmLookupCategory>().HasData(
                new BcmLookupCategory
                {
                    Id = 22, //Pre
                    Name = "Activity Classification",
                    Description = "Activity Classification",
                    System = 1,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 23, //BIA
                    Name = "Assessment Classification",
                    Description = "Assessment Classification",
                    System = 1,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 24, //BIA
                    Name = "Stage for Requirement",
                    Description = "Stage for Requirement",
                    System = 1,
                    CreatedBy = 1,
                    IsDeleted = false,
                });

            modelBuilder.Entity<BcmLookupData>().HasData(
            #region Activity Classification
                new BcmLookupData
                {
                    Id = 50,
                    Name = "Normal",
                    Description = "Normal",
                    IsActive = true,
                    BcmLookupCategoryId = 22,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 51,
                    Name = "important",
                    Description = "important",
                    IsActive = true,
                    BcmLookupCategoryId = 22,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 52,
                    Name = "Critical",
                    Description = "Critical",
                    IsActive = true,
                    BcmLookupCategoryId = 22,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
            #endregion

            #region Assessment Classification
                new BcmLookupData
                {
                    Id = 53,
                    Name = "Normal",
                    Description = "Normal",
                    IsActive = true,
                    BcmLookupCategoryId = 23,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 54,
                    Name = "important",
                    Description = "important",
                    IsActive = true,
                    BcmLookupCategoryId = 23,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 55,
                    Name = "Critical",
                    Description = "Critical",
                    IsActive = true,
                    BcmLookupCategoryId = 23,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
            #endregion

            #region Stage for Requirement
                new BcmLookupData
                {
                    Id = 56,
                    Name = "While re-starting",
                    Description = "While re-starting",
                    IsActive = true,
                    BcmLookupCategoryId = 24,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 57,
                    Name = "Normal",
                    Description = "Normal",
                    IsActive = true,
                    BcmLookupCategoryId = 24,
                    CreatedBy = 1,
                    IsDeleted = false,
                });
            #endregion
        }
    }
}
