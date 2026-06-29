using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Services.Main
{
    public class SysCitesService : GenericQueryService<SysCites, SysCitesDto, SysCites>, ISysCitesService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public SysCitesService(IQueryRepository<SysCites> queryRepository, IMainRepositoryManager mainRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._mainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<SysCitesDto>> Add(SysCitesDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysCitesDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<SysCites>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _mainRepositoryManager.SysCitesRepository.AddAndReturn(item);

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<SysCitesDto>(newEntity);


                return await Result<SysCitesDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<SysCitesDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<SysCitesEditDto>> Update(SysCitesEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysCitesEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _mainRepositoryManager.SysCitesRepository.GetById(entity.CityID);

            if (item == null) return await Result<SysCitesEditDto>.FailAsync($"--- there is no Data with this id: {entity.CityID}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _mainRepositoryManager.SysCitesRepository.Update(item);

            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysCitesEditDto>.SuccessAsync(_mapper.Map<SysCitesEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<SysCitesEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _mainRepositoryManager.SysCitesRepository.GetById(Id);
            if (item == null) return Result<SysCitesDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mainRepositoryManager.SysCitesRepository.Update(item);
            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysCitesDto>.SuccessAsync(_mapper.Map<SysCitesDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<SysCitesDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _mainRepositoryManager.SysCitesRepository.GetById(Id);
            if (item == null) return Result<SysCitesDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mainRepositoryManager.SysCitesRepository.Update(item);
            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysCitesDto>.SuccessAsync(_mapper.Map<SysCitesDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<SysCitesDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        Task<IResult<IEnumerable<SysCites>>> IGenericQueryService<SysCitesDto, SysCites>.GetAllVW(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        //public Task<IResult<IEnumerable<SysCites>>> GetAllVW(Expression<Func<SysCites, bool>> expression, CancellationToken cancellationToken = default)
        //{
        //    throw new NotImplementedException();
        //}

        //public Task<IResult<SysCites>> GetOneVW(Expression<Func<SysCites, bool>> expression, CancellationToken cancellationToken = default)
        //{
        //    throw new NotImplementedException();
        //}
    }
}
