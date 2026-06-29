using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Crises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Crises;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Crises;

namespace Logix.Application.Services.BCM.Crises
{
    public class BcmCmpCommandCenterService : GenericQueryService<BcmCmpCommandCenter, BcmCmpCommandCenterDto, BcmCmpCommandCenterVw>, IBcmCmpCommandCenterService
    {
        private readonly IBCMCrisesRepositoryManager _repositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly IQueryRepository<BcmCmpCommandCenter> queryRepository;
        public BcmCmpCommandCenterService(IQueryRepository<BcmCmpCommandCenter> queryRepository, IBCMCrisesRepositoryManager bCMCrisesRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMCrisesRepositoryManager;
            this._mapper = mapper;
            this.session = session;
            this.queryRepository = queryRepository;
        }

        public async Task<IResult<BcmCmpCommandCenterAddDto>> Add(BcmCmpCommandCenterAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCommandCenterAddDto>.FailAsync($"faild Add,{entity}");

            try
            {
                var item = _mapper.Map<BcmCmpCommandCenter>(entity);
                item.IsDeleted = false;
                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;
                var result = await _repositoryManager.BcmCmpCommandCenterRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var tem = _mapper.Map<BcmCmpCommandCenterAddDto>(item);

                return await Result<BcmCmpCommandCenterAddDto>.SuccessAsync(tem);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpCommandCenterAddDto>.FailAsync($"faild Add,{ex}");
            }
        }

        public async Task<List<CommandCenter>> GetCommandCenter(long planId , CancellationToken cancellationToken=default)
        {
            List<CommandCenter> list= new List<CommandCenter>();    
            try
            {
                var commantcenter= await queryRepository.GetAllFrom<BcmCmpCommandCenterVw>(c=>c.PlanId == planId && c.IsDeleted==false);

                if (commantcenter.Count() > 0)
                {
                    foreach (var c in commantcenter)
                    {
                        var Steup = await queryRepository.GetAllFrom<BcmCmpSetupCommandCenterVw>(s => s.IsDeleted == false && s.CommandCenterId == c.Id);
                        var steups = Steup.ToList();
                        CommandCenter command = new CommandCenter();
                        command.Id = c.Id;
                        command.Name = c.Name;
                        command.AlternateLocationName = c.AlternateLocationName;
                        command.PrimaryLocationName = c.PrimaryLocationName;
                        command.PositionsName = c.PositionsName;
                        command.Responsibility = c.Responsibility;
                        command.SetupCommandCenters = steups;
                        list.Add(command);
                    }

                    return list;

                }
                else
                {
                    return list;
                }

               
            }
            catch
            {
                return list;

            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmCmpCommandCenterRepository.GetById(Id);
            if (item != null)
            {
                item.IsDeleted = true;
                _repositoryManager.BcmCmpCommandCenterRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCommandCenterDto>(item);
                return await Result<BcmCmpCommandCenterDto>.SuccessAsync(result);
            }
            var items = _mapper.Map<BcmCmpCommandCenterDto>(item);
            return await Result<BcmCmpCommandCenterDto?>.FailAsync($"faild delet CommetCenter , massge: {items}");
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<BcmCmpCommandCenterEditDto>> Update(BcmCmpCommandCenterEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCmpCommandCenterEditDto>.FailAsync("fail update");

            try
            {
                var id = entity.Id;
                var item = await _repositoryManager.BcmCmpCommandCenterRepository.GetById(id);
                if (item == null) return await Result<BcmCmpCommandCenterEditDto>.FailAsync($"Id {entity.Id}");


                _mapper.Map(entity, item);
                item.ModifiedOn = DateTime.UtcNow;
                item.ModifiedBy = session.UserId;
                _repositoryManager.BcmCmpCommandCenterRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                var result = _mapper.Map<BcmCmpCommandCenterEditDto>(item);
                return await Result<BcmCmpCommandCenterEditDto>.SuccessAsync(result);
            }
            catch (Exception ex)
            {
                return await Result<BcmCmpCommandCenterEditDto>.FailAsync($"{ex.Message}");
            }
        }
    }
}
