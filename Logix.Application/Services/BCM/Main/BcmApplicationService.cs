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
    public class BcmApplicationService : GenericQueryService<BcmApplication, BcmApplicationDto, BcmApplication>, IBcmApplicationService //Application 
    {
        private readonly IBCMMainRepositoryManager _bCMMainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmApplicationService(IQueryRepository<BcmApplication> queryRepository, IBCMMainRepositoryManager mainRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bCMMainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmApplicationAddDto>> Add(BcmApplicationAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmApplicationAddDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmApplication>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMMainRepositoryManager.BcmApplicationRepository.AddAndReturn(item);

                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmApplicationAddDto>(newEntity);


                return await Result<BcmApplicationAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmApplicationAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmApplicationEditDto>> Update(BcmApplicationEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmApplicationEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _bCMMainRepositoryManager.BcmApplicationRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmApplicationEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMMainRepositoryManager.BcmApplicationRepository.Update(item);

            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmApplicationEditDto>.SuccessAsync(_mapper.Map<BcmApplicationEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmApplicationEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMMainRepositoryManager.BcmApplicationRepository.GetById(Id);
            if (item == null) return Result<BcmApplicationDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMMainRepositoryManager.BcmApplicationRepository.Update(item);
            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmApplicationDto>.SuccessAsync(_mapper.Map<BcmApplicationDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmApplicationDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMMainRepositoryManager.BcmApplicationRepository.GetById(Id);
            if (item == null) return Result<BcmApplicationDto>.Fail($"--- there is no Data with this id: {Id}---");

            //var parent = await _bCMMainRepositoryManager.BcmApplicationRepository.GetOne(p => p.ParentId == Id);
            //if (parent != null) return Result<BcmApplicationDto>.Fail($"--- there is related Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMMainRepositoryManager.BcmApplicationRepository.Update(item);
            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmApplicationDto>.SuccessAsync(_mapper.Map<BcmApplicationDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmApplicationDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
