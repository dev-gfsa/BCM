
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

    public class BcmCrThreatService : GenericQueryService<BcmCrThreat, BcmCrThreatDto, BcmCrThreatVw>, IBcmCrThreatService //BcmCrThreat <AccAccount, AccAccountDto, AccAccountsVw>, IAccAccountService
    {
        private readonly IBCMCRRepositoryManager _bCMCrThreatRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmCrThreatService(IQueryRepository<BcmCrThreat> queryRepository, IBCMCRRepositoryManager crThreatRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMCrThreatRepositoryManager = crThreatRepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmCrThreatAddDto>> Add(BcmCrThreatAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrThreatAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                // var test = await _bCMCrThreatRepositoryManager.BcmCrThreatRepository.GetAllFromView(x=>x.IsDeleted==false);
                var item = _mapper.Map<BcmCrThreat>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMCrThreatRepositoryManager.BcmCrThreatRepository.AddAndReturn(item);

                await _bCMCrThreatRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmCrThreatAddDto>(newEntity);


                return await Result<BcmCrThreatAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmCrThreatAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }
        }


        public async Task<IResult<BcmCrThreatEditDto>> Update(BcmCrThreatEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmCrThreatEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMCrThreatRepositoryManager.BcmCrThreatRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmCrThreatEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMCrThreatRepositoryManager.BcmCrThreatRepository.Update(item);

            try
            {
                await _bCMCrThreatRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatEditDto>.SuccessAsync(_mapper.Map<BcmCrThreatEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmCrThreatEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrThreatRepositoryManager.BcmCrThreatRepository.GetById(Id);
            if (item == null) return Result<BcmCrThreatDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMCrThreatRepositoryManager.BcmCrThreatRepository.Update(item);
            try
            {
                await _bCMCrThreatRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatDto>.SuccessAsync(_mapper.Map<BcmCrThreatDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrThreatDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrThreatRepositoryManager.BcmCrThreatRepository.GetById(Id);
            if (item == null) return Result<BcmCrThreatDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMCrThreatRepositoryManager.BcmCrThreatRepository.Update(item);
            try
            {
                await _bCMCrThreatRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatDto>.SuccessAsync(_mapper.Map<BcmCrThreatDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrThreatDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> UpdateParentId(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMCrThreatRepositoryManager.BcmCrThreatRepository.GetById(Id);
            if (item == null) return Result<BcmCrThreatDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = false;
            item.BcmcrclassId = item.Id;
            _bCMCrThreatRepositoryManager.BcmCrThreatRepository.Update(item);
            try
            {
                await _bCMCrThreatRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmCrThreatDto>.SuccessAsync(_mapper.Map<BcmCrThreatDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmCrThreatDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

    }


}
