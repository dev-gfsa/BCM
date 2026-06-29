using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.BIA;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Services.BCM.BIA
{
    public class BcmBiaResourcesRequiredService : GenericQueryService<BcmBiaResourcesRequired, BcmBiaResourcesRequiredDto, BcmBiaResourcesRequired>, IBcmBiaResourcesRequiredService //BiaResourcesRequired 
    {
        private readonly IBCMBIARepositoryManager _bCMBIARepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmBiaResourcesRequiredService(IQueryRepository<BcmBiaResourcesRequired> queryRepository, IBCMBIARepositoryManager BIARepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMBIARepositoryManager = BIARepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmBiaResourcesRequiredAddDto>> Add(BcmBiaResourcesRequiredAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaResourcesRequiredAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmBiaResourcesRequired>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMBIARepositoryManager.BcmBiaResourcesRequiredRepository.AddAndReturn(item);

                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBiaResourcesRequiredAddDto>(newEntity);


                return await Result<BcmBiaResourcesRequiredAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmBiaResourcesRequiredAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmBiaResourcesRequiredEditDto>> Update(BcmBiaResourcesRequiredEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaResourcesRequiredEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBIARepositoryManager.BcmBiaResourcesRequiredRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmBiaResourcesRequiredEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMBIARepositoryManager.BcmBiaResourcesRequiredRepository.Update(item);

            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaResourcesRequiredEditDto>.SuccessAsync(_mapper.Map<BcmBiaResourcesRequiredEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBiaResourcesRequiredEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaResourcesRequiredRepository.GetById(Id);
            if (item == null) return Result<BcmBiaResourcesRequiredDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaResourcesRequiredRepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaResourcesRequiredDto>.SuccessAsync(_mapper.Map<BcmBiaResourcesRequiredDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaResourcesRequiredDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaResourcesRequiredRepository.GetById(Id);
            if (item == null) return Result<BcmBiaResourcesRequiredDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaResourcesRequiredRepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaResourcesRequiredDto>.SuccessAsync(_mapper.Map<BcmBiaResourcesRequiredDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaResourcesRequiredDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
