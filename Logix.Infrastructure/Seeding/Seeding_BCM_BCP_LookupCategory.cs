using Logix.Domain.BCM.Main;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Seeding
{
    public static class Seeding_BCM_BCP_LookupCategory
    {
        public static void Seeding(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BcmLookupCategory>().HasData(
                new BcmLookupCategory
                {
                    Id = 25,
                    Name = "Approval State",
                    Description = "Approval State",
                    System = 1,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 26, //BIA
                    Name = "Business Function Option",
                    Description = "Business Function Option",
                    System = 1,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 27, //Main
                    Name = "Time Line",
                    Description = "Time Line",
                    System = 1,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 28, //BIA
                    Name = "BIA States",
                    Description = "BIA States",
                    System = 1,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 29, //BIA
                    Name = "BIA Classes",
                    Description = "BIA Classes",
                    System = 1,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 30, //BIA
                    Name = "BIA Categories",
                    Description = "BIA Categories",
                    System = 1,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 31, //BIA
                    Name = "Dependency Categories",
                    Description = "Dependency Categories",
                    System = 1,
                    CreatedBy = 1,
                    IsDeleted = false,
                });

            modelBuilder.Entity<BcmLookupData>().HasData(
            #region Approval State
                new BcmLookupData
                {
                    Id = 58,
                    Name = "Draft",
                    Description = "Draft",
                    IsActive = true,
                    BcmLookupCategoryId = 25,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 59,
                    Name = "Under Review",
                    Description = "Under Review",
                    IsActive = true,
                    BcmLookupCategoryId = 25,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
            #endregion

            #region Business Function Option
            new BcmLookupData
            {
                Id = 71,
                Name = "No",
                Description = "No",
                IsActive = true,
                BcmLookupCategoryId = 26,
                CreatedBy = 1,
                IsDeleted = false,
            },
            new BcmLookupData
            {
                Id = 72,
                Name = "Yes",
                Description = "Yes",
                IsActive = true,
                BcmLookupCategoryId = 26,
                CreatedBy = 1,
                IsDeleted = false,
            },
            new BcmLookupData
            {
                Id = 73,
                Name = "Partial",
                Description = "Partial",
                IsActive = true,
                BcmLookupCategoryId = 26,
                CreatedBy = 1,
                IsDeleted = false,
            },
            new BcmLookupData
            {
                Id = 74,
                Name = "Complete",
                Description = "Complete",
                IsActive = true,
                BcmLookupCategoryId = 25,
                CreatedBy = 1,
                IsDeleted = false,
            },
            #endregion

            #region Time Line
            new BcmLookupData
            {
                Id = 341,
                Name = "1 m",
                Description = "1 m",
                IsActive = true,
                BcmLookupCategoryId = 27,
                CreatedBy = 1,
                IsDeleted = false,
            },
            new BcmLookupData
            {
                Id = 342,
                Name = "30 min",
                Description = "30 min",
                IsActive = true,
                BcmLookupCategoryId = 27,
                CreatedBy = 1,
                IsDeleted = false,
            },
            new BcmLookupData
            {
                Id = 343,
                Name = "1 hr",
                Description = "1 hr",
                IsActive = true,
                BcmLookupCategoryId = 27,
                CreatedBy = 1,
                IsDeleted = false,
            },
            #endregion

            #region BIA States
            new BcmLookupData
            {
                Id = 351,
                Name = "Draft",
                Description = "Draft",
                IsActive = true,
                BcmLookupCategoryId = 28,
                CreatedBy = 1,
                IsDeleted = false,
            },
            new BcmLookupData
            {
                Id = 352,
                Name = "Approved",
                Description = "Approved",
                IsActive = true,
                BcmLookupCategoryId = 28,
                CreatedBy = 1,
                IsDeleted = false,
            },
            #endregion

            #region BIA Classes
            new BcmLookupData
            {
                Id = 353,
                Name = "Normal",
                Description = "Normal",
                IsActive = true,
                BcmLookupCategoryId = 29,
                CreatedBy = 1,
                IsDeleted = false,
            },
            new BcmLookupData
            {
                Id = 354,
                Name = "Important",
                Description = "Important",
                IsActive = true,
                BcmLookupCategoryId = 29,
                CreatedBy = 1,
                IsDeleted = false,
            },
            new BcmLookupData
            {
                Id = 355,
                Name = "Critical",
                Description = "Critical",
                IsActive = true,
                BcmLookupCategoryId = 29,
                CreatedBy = 1,
                IsDeleted = false,
            },
            #endregion

            #region BIA Categories
            new BcmLookupData
            {
                Id = 356,
                Name = "Process",
                Description = "Process",
                IsActive = true,
                BcmLookupCategoryId = 30,
                CreatedBy = 1,
                IsDeleted = false,
            },
            new BcmLookupData
            {
                Id = 357,
                Name = "Service",
                Description = "Service",
                IsActive = true,
                BcmLookupCategoryId = 30,
                CreatedBy = 1,
                IsDeleted = false,
            },
            #endregion

            #region Dependency Categories
            new BcmLookupData
            {
                Id = 358,
                Name = "Application",
                Description = "Application",
                IsActive = true,
                BcmLookupCategoryId = 31,
                CreatedBy = 1,
                IsDeleted = false,
            },
            new BcmLookupData
            {
                Id = 359,
                Name = "Vendor",
                Description = "Vendor",
                IsActive = true,
                BcmLookupCategoryId = 31,
                CreatedBy = 1,
                IsDeleted = false,
            }
            );
            #endregion

        }
    }
}
