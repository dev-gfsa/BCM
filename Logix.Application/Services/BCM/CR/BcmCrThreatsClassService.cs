using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CR;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CR;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BCM_CR;

namespace Logix.Application.Services.BCM.CR
{
    public class BcmCrThreatsClassService : GenericQueryService<BcmCrThreatsClass, BcmCrThreatsClassDto, BcmCrThreatsClass>, IBcmCrThreatsClassService //BcmCrThreatsClass 
    {
        private readonly IBCMCRRepositoryManager _bCMCrRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCrThreatsClassService(IQueryRepository<BcmCrThreatsClass> queryRepository, IBCMCRRepositoryManager crRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMCrRepositoryManager = crRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCrThreatsClassAddDto>> Add(BcmCrThreatsClassAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrThreatsClassAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCrThreatsClass>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMCrRepositoryManager.BcmCrThreatsClassRepository.AddAndReturn(item);

                await _bCMCrRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCrThreatsClassAddDto>(newEntity);


                return await Result<BcmCrThreatsClassAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCrThreatsClassAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCrThreatsClassEditDto>> Update(BcmCrThreatsClassEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrThreatsClassEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMCrRepositoryManager.BcmCrThreatsClassRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCrThreatsClassEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMCrRepositoryManager.BcmCrThreatsClassRepository.Update(item);

            try
            {
                await _bCMCrRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatsClassEditDto>.SuccessAsync(_mapper.Map<BcmCrThreatsClassEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCrThreatsClassEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrRepositoryManager.BcmCrThreatsClassRepository.GetById(Id);
            if (item == null) return Result<BcmCrThreatsClassDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMCrRepositoryManager.BcmCrThreatsClassRepository.Update(item);
            try
            {
                await _bCMCrRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatsClassDto>.SuccessAsync(_mapper.Map<BcmCrThreatsClassDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrThreatsClassDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrRepositoryManager.BcmCrThreatsClassRepository.GetById(Id);
            if (item == null) return Result<BcmCrThreatsClassDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMCrRepositoryManager.BcmCrThreatsClassRepository.Update(item);
            try
            {
                await _bCMCrRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatsClassDto>.SuccessAsync(_mapper.Map<BcmCrThreatsClassDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrThreatsClassDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
