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
    public class BcmContactService : GenericQueryService<BcmContact, BcmContactDto, BcmContact>, IBcmContactService //Contact 
    {
        private readonly IBCMMainRepositoryManager _bCMMainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmContactService(IQueryRepository<BcmContact> queryRepository, IBCMMainRepositoryManager mainRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._bCMMainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmContactAddDto>> Add(BcmContactAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmContactAddDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmContact>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMMainRepositoryManager.BcmContactRepository.AddAndReturn(item);

                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmContactAddDto>(newEntity);


                return await Result<BcmContactAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmContactAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmContactEditDto>> Update(BcmContactEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmContactEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _bCMMainRepositoryManager.BcmContactRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmContactEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMMainRepositoryManager.BcmContactRepository.Update(item);

            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmContactEditDto>.SuccessAsync(_mapper.Map<BcmContactEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmContactEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMMainRepositoryManager.BcmContactRepository.GetById(Id);
            if (item == null) return Result<BcmContactDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMMainRepositoryManager.BcmContactRepository.Update(item);
            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmContactDto>.SuccessAsync(_mapper.Map<BcmContactDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmContactDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMMainRepositoryManager.BcmContactRepository.GetById(Id);
            if (item == null) return Result<BcmContactDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMMainRepositoryManager.BcmContactRepository.Update(item);
            try
            {
                await _bCMMainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmContactDto>.SuccessAsync(_mapper.Map<BcmContactDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmContactDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
