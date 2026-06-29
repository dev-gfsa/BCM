using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.CDI;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.CDI;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.CDI;

namespace Logix.Application.Services.BCM.CDI
{


    public class BcmCdiEffectedDocumentsWithChangeService : GenericQueryService<BcmCdiEffectedDocumentsWithChange, BcmCdiEffectedDocumentsWithChangeDto, BcmCdiEffectedDocumentsWithChangeVw>, IBcmCdiEffectedDocumentsWithChangeService //BcmCdiEffectedDocumentsWithChange 
    {
        private readonly IBCMCDIRepositoryManager _bcmCdiRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCdiEffectedDocumentsWithChangeService(IQueryRepository<BcmCdiEffectedDocumentsWithChange> queryRepository, IBCMCDIRepositoryManager cdiRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmCdiRepositoryManager = cdiRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCdiEffectedDocumentsWithChangeAddDto>> Add(BcmCdiEffectedDocumentsWithChangeAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCdiEffectedDocumentsWithChangeAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCdiEffectedDocumentsWithChange>(entity);

                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.UtcNow;

                var newEntity = await _bcmCdiRepositoryManager.BcmCdiEffectedDocumentsWithChangeRepository.AddAndReturn(item);

                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCdiEffectedDocumentsWithChangeAddDto>(newEntity);


                return await Result<BcmCdiEffectedDocumentsWithChangeAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCdiEffectedDocumentsWithChangeAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCdiEffectedDocumentsWithChangeEditDto>> Update(BcmCdiEffectedDocumentsWithChangeEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCdiEffectedDocumentsWithChangeEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmCdiRepositoryManager.BcmCdiEffectedDocumentsWithChangeRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCdiEffectedDocumentsWithChangeEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmCdiRepositoryManager.BcmCdiEffectedDocumentsWithChangeRepository.Update(item);

            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiEffectedDocumentsWithChangeEditDto>.SuccessAsync(_mapper.Map<BcmCdiEffectedDocumentsWithChangeEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCdiEffectedDocumentsWithChangeEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCdiRepositoryManager.BcmCdiEffectedDocumentsWithChangeRepository.GetById(Id);
            if (item == null) return Result<BcmCdiEffectedDocumentsWithChangeDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCdiRepositoryManager.BcmCdiEffectedDocumentsWithChangeRepository.Update(item);
            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiEffectedDocumentsWithChangeDto>.SuccessAsync(_mapper.Map<BcmCdiEffectedDocumentsWithChangeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCdiEffectedDocumentsWithChangeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCdiRepositoryManager.BcmCdiEffectedDocumentsWithChangeRepository.GetById(Id);
            if (item == null) return Result<BcmCdiEffectedDocumentsWithChangeDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCdiRepositoryManager.BcmCdiEffectedDocumentsWithChangeRepository.Update(item);
            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiEffectedDocumentsWithChangeDto>.SuccessAsync(_mapper.Map<BcmCdiEffectedDocumentsWithChangeDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCdiEffectedDocumentsWithChangeDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
