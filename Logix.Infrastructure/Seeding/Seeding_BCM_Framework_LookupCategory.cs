using Logix.Domain.BCM.Main;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Seeding
{
    public static class Seeding_BCM_Framework_LookupCategory
    {
        public static void Seeding(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BcmLookupCategory>().HasData(
                new BcmLookupCategory
                {
                    Id = 20,
                    Name = "Team Types",
                    Description = "Team Types",
                    System = 1,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 21,
                    Name = "Resolution States",
                    Description = "Resolution States",
                    System = 1,
                    CreatedBy = 1,
                    IsDeleted = false,
                });

            modelBuilder.Entity<BcmLookupData>().HasData(
            #region Team Types
                new BcmLookupData
                {
                    Id = 30,
                    Name = "Crisis Management",
                    Description = "Crisis Management",
                    IsActive = true,
                    BcmLookupCategoryId = 20,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 31,
                    Name = "Disaster Recovery",
                    Description = "Disaster Recovery",
                    IsActive = true,
                    BcmLookupCategoryId = 20,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
            #endregion

            #region Resolution State
                new BcmLookupData
                {
                    Id = 33,
                    Name = "Implemented",
                    Description = "Implemented",
                    IsActive = true,
                    BcmLookupCategoryId = 21,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 34,
                    Name = "In progress",
                    Description = "In progress",
                    IsActive = true,
                    BcmLookupCategoryId = 21,
                    CreatedBy = 1,
                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 35,
                    Name = "Cancelled",
                    Description = "Cancelled",
                    IsActive = true,
                    BcmLookupCategoryId = 21,
                    CreatedBy = 1,
                    IsDeleted = false,
                });
            #endregion
        }
    }
}
