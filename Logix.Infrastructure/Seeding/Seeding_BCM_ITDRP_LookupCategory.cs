using Logix.Domain.BCM.Main;
using Microsoft.EntityFrameworkCore;

namespace Logix.Infrastructure.Seeding
{
    public static class Seeding_BCM_ITDRP_LookupCategory
    {
        public static void Seeding(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BcmLookupCategory>().HasData(
                new BcmLookupCategory
                {
                    Id = 50,
                    Name = "Approval State ITPlan",
                    Description = "Approval State ITPlan",
                    System = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 51,
                    Name = "Location Types ITPlan",
                    Description = "Location Types ITPlan",
                    System = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 52,
                    Name = "Contact Levels",
                    Description = "Contact Levels",
                    System = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupCategory
                {
                    Id = 53,
                    Name = "ActionIsEffective",
                    Description = "ActionIsEffective",
                    System = 1,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                 new BcmLookupCategory
                 {
                     Id = 54,
                     Name = "ExternalOrInternal",
                     Description = "ExternalOrInternal",
                     System = 1,
                     CreatedBy = 1,

                     IsDeleted = false,
                 });

            modelBuilder.Entity<BcmLookupData>().HasData(
            #region Approval State ITPlan
                new BcmLookupData
                {
                    Id = 214,
                    Name = "Approved",
                    Description = "Approved",
                    IsActive = true,
                    BcmLookupCategoryId = 50,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 215,
                    Name = "Not approved",
                    Description = "Not approved",
                    IsActive = true,
                    BcmLookupCategoryId = 50,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 216,
                    Name = "Pending",
                    Description = "Pending",
                    IsActive = true,
                    BcmLookupCategoryId = 50,
                    CreatedBy = 1,

                    IsDeleted = false,
                },

            #endregion

            #region Location Types ITPlan
                new BcmLookupData
                {
                    Id = 217,
                    Name = "primary",
                    Description = "primary",
                    IsActive = true,
                    BcmLookupCategoryId = 51,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 218,
                    Name = "Alternate",
                    Description = "Alternate",
                    IsActive = true,
                    BcmLookupCategoryId = 51,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
            #endregion
            #region ExternalOrInternal
                new BcmLookupData
                {
                    Id = 219,
                    Name = "Internal",
                    Description = "Internal",
                    IsActive = true,
                    BcmLookupCategoryId = 54,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 220,
                    Name = "External",
                    Description = "External",
                    IsActive = true,
                    BcmLookupCategoryId = 54,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
            #endregion

            #region Contact Levels
                new BcmLookupData
                {
                    Id = 221,
                    Name = "Primary",
                    Description = "Primary",
                    IsActive = true,
                    BcmLookupCategoryId = 52,
                    CreatedBy = 1,

                    IsDeleted = false,
                },
                new BcmLookupData
                {
                    Id = 222,
                    Name = "Secondary",
                    Description = "Secondary",
                    IsActive = true,
                    BcmLookupCategoryId = 52,
                    CreatedBy = 1,

                    IsDeleted = false,
                });
            #endregion

            #region ActionIsEffective
            new BcmLookupData
            {
                Id = 223,
                Name = "Yes",
                Description = "Yes",
                IsActive = true,
                BcmLookupCategoryId = 53,
                CreatedBy = 1,

                IsDeleted = false,
            };
            new BcmLookupData
            {
                Id = 224,
                Name = "No",
                Description = "No",
                IsActive = true,
                BcmLookupCategoryId = 53,
                CreatedBy = 1,

                IsDeleted = false,
            };
            new BcmLookupData
            {
                Id = 225,
                Name = "NA",
                Description = "NA",
                IsActive = true,
                BcmLookupCategoryId = 53,
                CreatedBy = 1,

                IsDeleted = false,
            };
            #endregion

        }
    }
}
