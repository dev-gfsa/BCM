using Logix.Domain.BCM.Main;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Seeding
{
    public static class Seeding_BCM_LookupCategory
    {
        public static void Seeding(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BcmLookupCategory>().HasData(
                new BcmLookupCategory
                {
                    Id = 1,
                    Name = "Countries",
                    Description = "Countries",
                    System = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 2,
                    Name = "Location Types",
                    Description = "Location Types",
                    System = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 3,
                    Name = "Document Types",
                    Description = "Document Types",
                    System = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 4,
                    Name = "Process Activity Classification",
                    Description = "Process Activity Classification",
                    System = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                });

            modelBuilder.Entity<BcmLookupData>().HasData(
            #region Countries
                new BcmLookupData
                {
                    Id = 1,
                    Name = "Saudi Arabia",
                    Description = "Saudi Arabia",
                    IsActive = true,
                    BcmLookupCategoryId = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 2,
                    Name = "United Arab Emirates",
                    Description = "United Arab Emirates",
                    IsActive = true,
                    BcmLookupCategoryId = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 3,
                    Name = "Kuwait",
                    Description = "Kuwait",
                    IsActive = true,
                    BcmLookupCategoryId = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 4,
                    Name = "Qatar",
                    Description = "Qatar",
                    IsActive = true,
                    BcmLookupCategoryId = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 5,
                    Name = "Bahrain",
                    Description = "Bahrain",
                    IsActive = true,
                    BcmLookupCategoryId = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 6,
                    Name = "Egypt",
                    Description = "Egypt",
                    IsActive = true,
                    BcmLookupCategoryId = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 7,
                    Name = "Yemen",
                    Description = "Yemen",
                    IsActive = true,
                    BcmLookupCategoryId = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                },

            #endregion

            #region Location Types
                new BcmLookupData
                {
                    Id = 8,
                    Name = "Main",
                    Description = "Main",
                    IsActive = true,
                    BcmLookupCategoryId = 2,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 9,
                    Name = "Recover",
                    Description = "Recover",
                    IsActive = true,
                    BcmLookupCategoryId = 2,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
            #endregion

            #region Document Types
                new BcmLookupData
                {
                    Id = 10,
                    Name = "Schedule",
                    Description = "Schedule",
                    IsActive = true,
                    BcmLookupCategoryId = 3,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 11,
                    Name = "Contract",
                    Description = "Contract",
                    IsActive = true,
                    BcmLookupCategoryId = 3,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 12,
                    Name = "Inventory",
                    Description = "Inventory",
                    IsActive = true,
                    BcmLookupCategoryId = 3,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
            #endregion

            #region Process Activity Classification
                new BcmLookupData
                {
                    Id = 13,
                    Name = "Normal",
                    Description = "Normal",
                    IsActive = true,
                    BcmLookupCategoryId = 4,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 14,
                    Name = "important",
                    Description = "important",
                    IsActive = true,
                    BcmLookupCategoryId = 4,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 15,
                    Name = "Critical",
                    Description = "Critical",
                    IsActive = true,
                    BcmLookupCategoryId = 4,
                    CreatedBy = 1,

                    IsDeleted = false,
                });
            #endregion

        }
    }
}
