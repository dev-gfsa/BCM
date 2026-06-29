using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Main;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Services.BCM.Main
{
    public class BcmLookupDataService : GenericQueryService<BcmLookupData, BcmLookupDataDto, BcmLookupData>, IBcmLookupDataService //LookupData 
    {
        private readonly IBCMMainRepositoryManager _bCMMainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmLookupDataService(IQueryRepository<BcmLookupData> queryRepository, IBCMMainRepositoryManager mainRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bCMMainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmLookupDataAddDto>> Add(BcmLookupDataAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmLookupDataAddDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmLookupData>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMMainRepositoryManager.BcmLookupDataRepository.AddAndReturn(item);

                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmLookupDataAddDto>(newEntity);


                return await Result<BcmLookupDataAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmLookupDataAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmLookupDataEditDto>> Update(BcmLookupDataEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmLookupDataEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _bCMMainRepositoryManager.BcmLookupDataRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmLookupDataEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMMainRepositoryManager.BcmLookupDataRepository.Update(item);

            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmLookupDataEditDto>.SuccessAsync(_mapper.Map<BcmLookupDataEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmLookupDataEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMMainRepositoryManager.BcmLookupDataRepository.GetById(Id);
            if (item == null) return Result<BcmLookupDataDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMMainRepositoryManager.BcmLookupDataRepository.Update(item);
            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmLookupDataDto>.SuccessAsync(_mapper.Map<BcmLookupDataDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmLookupDataDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMMainRepositoryManager.BcmLookupDataRepository.GetById(Id);
            if (item == null) return Result<BcmLookupDataDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMMainRepositoryManager.BcmLookupDataRepository.Update(item);
            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmLookupDataDto>.SuccessAsync(_mapper.Map<BcmLookupDataDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmLookupDataDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
