using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WH;
using Logix.Application.Wrapper;
using Logix.Domain.WH;

namespace Logix.Application.Services.WH
{

    public class WhInventoriesDetaileService : GenericQueryService<WhInventoriesDetaile, WhInventoriesDetaileDto>, IWhInventoriesDetaileService
    {

        private readonly IMapper _mapper;
        private readonly IWhRepositoryManager whRepositoryManager;
        private readonly ISessionHelper session;

        public WhInventoriesDetaileService(IQueryRepository<WhInventoriesDetaile> queryRepository, IWhRepositoryManager whRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {


            this.whRepositoryManager = whRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<WhInventoriesDetaileDto>> Add(WhInventoriesDetaileDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WhInventoriesDetaileDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<WhInventoriesDetaile>(entity);
                var newEntity = await whRepositoryManager.WhInventoriesDetaileRepository.AddAndReturn(item);

                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<WhInventoriesDetaileDto>(newEntity);


                return await Result<WhInventoriesDetaileDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<WhInventoriesDetaileDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<WhInventoriesDetaileEditDto>> Update(WhInventoriesDetaileEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WhInventoriesDetaileEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await whRepositoryManager.WhInventoriesDetaileRepository.GetById(entity.Id);

            if (item == null) return await Result<WhInventoriesDetaileEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            whRepositoryManager.WhInventoriesDetaileRepository.Update(item);

            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhInventoriesDetaileEditDto>.SuccessAsync(_mapper.Map<WhInventoriesDetaileEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<WhInventoriesDetaileEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await whRepositoryManager.WhInventoriesDetaileRepository.GetById(Id);
            if (item == null) return Result<WhInventoriesDetaileDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            whRepositoryManager.WhInventoriesDetaileRepository.Update(item);
            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhInventoriesDetaileDto>.SuccessAsync(_mapper.Map<WhInventoriesDetaileDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WhInventoriesDetaileDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await whRepositoryManager.WhInventoriesDetaileRepository.GetById(Id);
            if (item == null) return Result<WhInventoriesDetaileDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            whRepositoryManager.WhInventoriesDetaileRepository.Update(item);
            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhInventoriesDetaileDto>.SuccessAsync(_mapper.Map<WhInventoriesDetaileDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WhInventoriesDetaileDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}


