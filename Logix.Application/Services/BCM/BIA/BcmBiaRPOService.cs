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
    public class BcmBiaRPOService : GenericQueryService<BcmBiaRPO, BcmBiaRPODto, BcmBiaRPO>, IBcmBiaRPOService //BiaRPO 
    {
        private readonly IBCMBIARepositoryManager _bCMBIARepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmBiaRPOService(IQueryRepository<BcmBiaRPO> queryRepository, IBCMBIARepositoryManager BIARepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMBIARepositoryManager = BIARepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmBiaRPOAddDto>> Add(BcmBiaRPOAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaRPOAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmBiaRPO>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMBIARepositoryManager.BcmBiaRPORepository.AddAndReturn(item);

                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBiaRPOAddDto>(newEntity);


                return await Result<BcmBiaRPOAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmBiaRPOAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmBiaRPOEditDto>> Update(BcmBiaRPOEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaRPOEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBIARepositoryManager.BcmBiaRPORepository.GetById(entity.Id);

            if (item == null) return await Result<BcmBiaRPOEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMBIARepositoryManager.BcmBiaRPORepository.Update(item);

            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaRPOEditDto>.SuccessAsync(_mapper.Map<BcmBiaRPOEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBiaRPOEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaRPORepository.GetById(Id);
            if (item == null) return Result<BcmBiaRPODto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaRPORepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaRPODto>.SuccessAsync(_mapper.Map<BcmBiaRPODto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaRPODto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaRPORepository.GetById(Id);
            if (item == null) return Result<BcmBiaRPODto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaRPORepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaRPODto>.SuccessAsync(_mapper.Map<BcmBiaRPODto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaRPODto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
