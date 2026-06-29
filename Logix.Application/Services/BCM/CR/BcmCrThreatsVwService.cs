using AutoMapper;
using Logix.Application.Common;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CR;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Services.BCM.CR
{
    public class BcmCrThreatsVwService : GenericQueryService<BcmCrThreatVw, BcmCrThreatVw, BcmCrThreatVw>, IBcmCrThreatsVwService
    {
        private readonly IBCMCRRepositoryManager _bcmThreatVwRepositoryManager;

        private readonly IMapper _mapper;
        private readonly ISessionHelper session;

        public BcmCrThreatsVwService(IQueryRepository<BcmCrThreatVw> queryRepository, IBCMCRRepositoryManager crThreatVwRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bcmThreatVwRepositoryManager = crThreatVwRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
    }
}
