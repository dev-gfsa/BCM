using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Interfaces.IServices.WA;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Services.Main
{
    public class CrmEmailTemplateAttachService : GenericQueryService<CrmEmailTemplateAttach, CrmEmailTemplateAttachDto, CrmEmailTemplateAttach>, ICrmEmailTemplateAttachService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;

        private readonly IMapper _mapper;
        private readonly ISessionHelper _session;
        private readonly IWhatsappBusinessService waService;
        private readonly ILocalizationService localization;
        public CrmEmailTemplateAttachService(IQueryRepository<CrmEmailTemplateAttach> queryRepository, IMainRepositoryManager mainRepositoryManager, IMapper mapper, ISessionHelper session, IWhatsappBusinessService waService, ILocalizationService localization) : base(queryRepository, mapper)
        {
            this._mainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;

            this._session = session;
            this.waService = waService;

            this.localization = localization;
        }

        public Task<IResult<CrmEmailTemplateAttachDto>> Add(CrmEmailTemplateAttachDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<CrmEmailTemplateAttachEditDto>> Update(CrmEmailTemplateAttachEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
