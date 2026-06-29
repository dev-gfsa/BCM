using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WH;
using Logix.Application.Wrapper;
using Logix.Domain.WH;

namespace Logix.Application.Services.WH
{

    public class WhUnitService : GenericQueryService<WhUnit, WhUnitDto>, IWhUnitService
    {

        private readonly IMapper _mapper;
        private readonly IWhRepositoryManager whRepositoryManager;
        private readonly ISessionHelper session;

        public WhUnitService(IQueryRepository<WhUnit> queryRepository, IWhRepositoryManager whRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {


            this.whRepositoryManager = whRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<WhUnitDto>> Add(WhUnitDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WhUnitDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<WhUnit>(entity);
                var newEntity = await whRepositoryManager.WhUnitRepository.AddAndReturn(item);

                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<WhUnitDto>(newEntity);


                return await Result<WhUnitDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<WhUnitDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<WhUnitEditDto>> Update(WhUnitEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WhUnitEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await whRepositoryManager.WhUnitRepository.GetById(entity.UnitId);

            if (item == null) return await Result<WhUnitEditDto>.FailAsync($"--- there is no Data with this id: {entity.UnitId}---");
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            whRepositoryManager.WhUnitRepository.Update(item);

            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhUnitEditDto>.SuccessAsync(_mapper.Map<WhUnitEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<WhUnitEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await whRepositoryManager.WhUnitRepository.GetById(Id);
            if (item == null) return Result<WhUnitDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            whRepositoryManager.WhUnitRepository.Update(item);
            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhUnitDto>.SuccessAsync(_mapper.Map<WhUnitDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WhUnitDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await whRepositoryManager.WhUnitRepository.GetById(Id);
            if (item == null) return Result<WhUnitDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            whRepositoryManager.WhUnitRepository.Update(item);
            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhUnitDto>.SuccessAsync(_mapper.Map<WhUnitDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WhUnitDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}
