using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logix.Application.Interfaces.IRepositories.BCM.Crises;
using Logix.Domain.BCM.Crises;
using Logix.Infrastructure.DbContexts;

namespace Logix.Infrastructure.Repositories.BCM.Crises
{
    public class BcmCmpRelatedCrisesResponsePlanRepository:GenericRepository<BcmCmpRelatedCrisesResponsePlan>, IBcmCmpRelatedCrisesResponsePlanRepository
    {
        public BcmCmpRelatedCrisesResponsePlanRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
