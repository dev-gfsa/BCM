using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Interfaces.IRepositories.BCM.BIA;
using Logix.Domain.BCM.BIA;
using Logix.Infrastructure.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace Logix.Infrastructure.Repositories.BCM.BIA
{
    public class BcmBiaDependencyRepository : GenericRepository<BcmBiaDependency>, IBcmBiaDependencyRepository //BiaDependency 
    {
        private readonly ApplicationDbContext dbContext;

        public BcmBiaDependencyRepository(ApplicationDbContext context) : base(context)
        {
            this.dbContext = context;
        }

        public async Task<IEnumerable<BcmBiaDependencyDto>> GetAllDependency(long BiaId)
        {
            var result = await dbContext.BcmBiaDependencies
                .Where(depen => depen.IsDeleted == false && depen.BcmBiaAssessmentId == BiaId)
                .GroupJoin(
                    dbContext.BcmBiaDependencyOwners.Where(own => own.IsDeleted == false),
                    depen => depen.Id,
                    owner => owner.BcmBiaDependencyId,
                    (depen, owners) => new
                    {
                        Dependency = depen,
                        Owners = owners
                    }
                )
                .SelectMany(
                    x => x.Owners.DefaultIfEmpty(),
                    (depen, owner) => new
                    {
                        depen.Dependency,
                        Owner = owner
                    }
                )
                .GroupBy(
                    x => new
                    {
                        x.Dependency.Id,
                        x.Dependency.Name,
                        x.Dependency.Description,
                        x.Dependency.Type
                    },
                    (key, grouped) => new BcmBiaDependencyDto
                    {
                        Id = key.Id,
                        Name = key.Name,
                        Description = key.Description,
                        Type = key.Type,
                        Owner =string.Join( ",",grouped
                            .Where(x => x.Owner != null)
                            .Select(x => x.Owner.Name)
                            .ToList())
                    }
                )
                .ToListAsync();

            return result;
        }
    }
}
