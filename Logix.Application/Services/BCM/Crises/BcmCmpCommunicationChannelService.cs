using System.Threading;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Crises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;
using static Dapper.SqlMapper;

namespace Logix.Application.Services.BCM.Crises
{
    public class BcmCmpCommunicationChannelService : GenericQueryService<BcmCmpCommunicationChannel, BcmCmpCommunicationChannelDto, BcmCmpCommunicationChannelsVw>, IBcmCmpCommunicationChannelService
    {

        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private IQueryRepository<BcmCmpCommunicationChannel> queryRepository;
        public BcmCmpCommunicationChannelService(IQueryRepository<BcmCmpCommunicationChannel> queryRepository, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
            this.queryRepository = queryRepository;
        }

        public async Task<IResult<BcmCmpCommunicationChannelAddDto>> Add(BcmCmpCommunicationChannelAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCommunicationChannelAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCmpCommunicationChannel>(entity);
                item.CreatedOn = DateTime.Now;
                item.CreatedBy = session.UserId;
                item.IsDeleted = false;
                var don = await _repositoryManager.BcmCmpCommunicationChannelRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCommunicationChannelAddDto>(don);

                return await Result<BcmCmpCommunicationChannelAddDto>.SuccessAsync(result);


            }
            catch (Exception exc)
            {

                return await Result<BcmCmpCommunicationChannelAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmCmpCommunicationChannelRepository.GetById(Id);
            if (item != null)
            {
                item.IsDeleted = true;
                _repositoryManager.BcmCmpCommunicationChannelRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCommunicationChannelDto>(item);
                return await Result<BcmCmpCommunicationChannelDto>.SuccessAsync(result);
            }
            var items = _mapper.Map<BcmCmpCommunicationChannelDto>(item);
            return await Result<BcmCmpCommunicationChannelDto?>.FailAsync($"Faild Delet, massge: {items}");
        }

       
        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpCommunicationChannelEditDto>> Update(BcmCmpCommunicationChannelEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCommunicationChannelEditDto>.FailAsync("fail update");

            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpCommunicationChannelRepository.GetById(id);
                if (item == null) return await Result<BcmCmpCommunicationChannelEditDto>.FailAsync($"Id {entity.Id}");


                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _repositoryManager.BcmCmpCommunicationChannelRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCommunicationChannelEditDto>(item);
                return await Result<BcmCmpCommunicationChannelEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpCommunicationChannelEditDto>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<List<CommunicationChannel>> GetCommunicationChannel(long Id, CancellationToken cancellationToken = default)
        {
            List<CommunicationChannel> communicationChannels = new List<CommunicationChannel>();
            var communtication = await queryRepository.GetAllFrom<BcmCmpCommunicationChannelsVw>(c => c.PlanId == Id && c.IsDeleted == false);
            var Audiance = await queryRepository.GetAllFrom<BcmCmpCommunicationChannelsTargetAudianceTypeVw>(x => x.IsDeleted == false);
            var Audiances = Audiance.AsQueryable();

            try
            {
                foreach (var item in communtication)
                {
                    var nameAdiances = Audiances.Where(x => x.CommunicationChanneId == item.Id).Select(a => a.Name).ToList();
                    CommunicationChannel Communication = new CommunicationChannel();
                    Communication.Id = item.Id;
                    Communication.Name = item.Name;
                    Communication.Wcplan = item.Wcplan;
                    Communication.Audiance = string.Join(",", nameAdiances);
                    Communication.CommTeam = item.CommTeam;
                    Communication.TeamComm=item.TeamComm;
                    communicationChannels.Add(Communication);
                }

                return communicationChannels;
            }
            catch (Exception ex)
            {
                return communicationChannels;
            }
        }
    }
}
