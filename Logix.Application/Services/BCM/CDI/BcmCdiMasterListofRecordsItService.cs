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


    public class BcmCdiMasterListofRecordsItService : GenericQueryService<BcmCdiMasterListofRecordsIt, BcmCdiMasterListofRecordsItDto, BcmCdiMasterListofRecordsItVw>, IBcmCdiMasterListofRecordsItService //BcmCdiMasterListofRecordsIt 
    {
        private readonly IBCMCDIRepositoryManager _bcmCdiRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCdiMasterListofRecordsItService(IQueryRepository<BcmCdiMasterListofRecordsIt> queryRepository, IBCMCDIRepositoryManager cdiMasterListofRecoItRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bcmCdiRepositoryManager = cdiMasterListofRecoItRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCdiMasterListofRecordsItAddDto>> Add(BcmCdiMasterListofRecordsItAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCdiMasterListofRecordsItAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmCdiMasterListofRecordsIt>(entity);

                item.CreateBy = session.UserId;
                item.CreateOn = DateTime.UtcNow;

                var newEntity = await _bcmCdiRepositoryManager.BcmCdiMasterListofRecordsItRepository.AddAndReturn(item);

                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCdiMasterListofRecordsItAddDto>(newEntity);


                return await Result<BcmCdiMasterListofRecordsItAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCdiMasterListofRecordsItAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmCdiMasterListofRecordsItEditDto>> Update(BcmCdiMasterListofRecordsItEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCdiMasterListofRecordsItEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bcmCdiRepositoryManager.BcmCdiMasterListofRecordsItRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCdiMasterListofRecordsItEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bcmCdiRepositoryManager.BcmCdiMasterListofRecordsItRepository.Update(item);

            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiMasterListofRecordsItEditDto>.SuccessAsync(_mapper.Map<BcmCdiMasterListofRecordsItEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCdiMasterListofRecordsItEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCdiRepositoryManager.BcmCdiMasterListofRecordsItRepository.GetById(Id);
            if (item == null) return Result<BcmCdiMasterListofRecordsItDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCdiRepositoryManager.BcmCdiMasterListofRecordsItRepository.Update(item);
            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiMasterListofRecordsItDto>.SuccessAsync(_mapper.Map<BcmCdiMasterListofRecordsItDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCdiMasterListofRecordsItDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bcmCdiRepositoryManager.BcmCdiMasterListofRecordsItRepository.GetById(Id);
            if (item == null) return Result<BcmCdiMasterListofRecordsItDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bcmCdiRepositoryManager.BcmCdiMasterListofRecordsItRepository.Update(item);
            try
            {
                await _bcmCdiRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCdiMasterListofRecordsItDto>.SuccessAsync(_mapper.Map<BcmCdiMasterListofRecordsItDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCdiMasterListofRecordsItDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
