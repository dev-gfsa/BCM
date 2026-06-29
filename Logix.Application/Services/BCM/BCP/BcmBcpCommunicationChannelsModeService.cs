using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BCP;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.BCP;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCP;

namespace Logix.Application.Services.BCM.BCP
{
    public class BcmBcpCommunicationChannelsModeService : GenericQueryService<BcmBcpCommunicationChannelsMode, BcmBcpCommunicationChannelsModeDto, BcmBcpCommunicationChannelsModesVw>, IBcmBcpCommunicationChannelsModeService //BcmBcpCommunicationChannelsMode 
    {
        private readonly IBCMBCPRepositoryManager _bCMBCPRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmBcpCommunicationChannelsModeService(IQueryRepository<BcmBcpCommunicationChannelsMode> queryRepository, IBCMBCPRepositoryManager BCPRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMBCPRepositoryManager = BCPRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmBcpCommunicationChannelsModeDto>> Add(BcmBcpCommunicationChannelsModeDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcpCommunicationChannelsModeDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmBcpCommunicationChannelsMode>(entity);

                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.UtcNow;

                var newEntity = await _bCMBCPRepositoryManager.BcmBcpCommunicationChannelsModeRepository.AddAndReturn(item);

                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBcpCommunicationChannelsModeDto>(newEntity);


                return await Result<BcmBcpCommunicationChannelsModeDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmBcpCommunicationChannelsModeDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmBcpCommunicationChannelsModeEditDto>> Update(BcmBcpCommunicationChannelsModeEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBcpCommunicationChannelsModeEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBCPRepositoryManager.BcmBcpCommunicationChannelsModeRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmBcpCommunicationChannelsModeEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMBCPRepositoryManager.BcmBcpCommunicationChannelsModeRepository.Update(item);

            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpCommunicationChannelsModeEditDto>.SuccessAsync(_mapper.Map<BcmBcpCommunicationChannelsModeEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBcpCommunicationChannelsModeEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBCPRepositoryManager.BcmBcpCommunicationChannelsModeRepository.GetById(Id);
            if (item == null) return Result<BcmBcpCommunicationChannelsModeDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBCPRepositoryManager.BcmBcpCommunicationChannelsModeRepository.Update(item);
            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpCommunicationChannelsModeDto>.SuccessAsync(_mapper.Map<BcmBcpCommunicationChannelsModeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcpCommunicationChannelsModeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBCPRepositoryManager.BcmBcpCommunicationChannelsModeRepository.GetById(Id);
            if (item == null) return Result<BcmBcpCommunicationChannelsModeDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBCPRepositoryManager.BcmBcpCommunicationChannelsModeRepository.Update(item);
            try
            {
                await _bCMBCPRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBcpCommunicationChannelsModeDto>.SuccessAsync(_mapper.Map<BcmBcpCommunicationChannelsModeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBcpCommunicationChannelsModeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
