using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WF;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WF;
using Logix.Application.Wrapper;
using Logix.Domain.WF;

namespace Logix.Application.Services.WF
{
    public class WfStepsNotificationService : GenericQueryService<WfStepsNotification, WfStepsNotificationDto, WfStepsNotification>, IWfStepsNotificationService
    {

        private readonly ILocalizationService localization;
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly IWFRepositoryManager wFRepositoryManager;

        public WfStepsNotificationService(IQueryRepository<WfStepsNotification> queryRepository, IMainRepositoryManager mainRepositoryManager, IMapper mapper, ISessionHelper session, ILocalizationService localization, IWFRepositoryManager wFRepositoryManager) : base(queryRepository, mapper)
        {
            this._mainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;

            this.localization = localization;
            this.wFRepositoryManager = wFRepositoryManager;
        }

        public Task<IResult<WfStepsNotificationDto>> Add(WfStepsNotificationDto entity, CancellationToken cancellationToken = default)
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

        public Task<IResult<WfStepsNotificationEditDto>> Update(WfStepsNotificationEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
