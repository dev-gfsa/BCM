using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.WH;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.WH;
using Logix.Application.Wrapper;
using Logix.Domain.WH;

namespace Logix.Application.Services.WH
{

    public class WhItemTemplateService : GenericQueryService<WhItemTemplate, WhItemTemplateDto>, IWhItemTemplateService
    {

        private readonly IMapper _mapper;
        private readonly IWhRepositoryManager whRepositoryManager;
        private readonly ISessionHelper session;

        public WhItemTemplateService(IQueryRepository<WhItemTemplate> queryRepository, IWhRepositoryManager whRepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {


            this.whRepositoryManager = whRepositoryManager;
            this._mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<WhItemTemplateDto>> Add(WhItemTemplateDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WhItemTemplateDto>.FailAsync($"Error in Add of: {this.GetType()}, the passed entity is NULL !!!.");

            try
            {

                var item = _mapper.Map<WhItemTemplate>(entity);
                var newEntity = await whRepositoryManager.WhItemTemplateRepository.AddAndReturn(item);

                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<WhItemTemplateDto>(newEntity);


                return await Result<WhItemTemplateDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<WhItemTemplateDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<WhItemTemplateEditDto>> Update(WhItemTemplateEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<WhItemTemplateEditDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await whRepositoryManager.WhItemTemplateRepository.GetById(entity.Id);

            if (item == null) return await Result<WhItemTemplateEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            whRepositoryManager.WhItemTemplateRepository.Update(item);

            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhItemTemplateEditDto>.SuccessAsync(_mapper.Map<WhItemTemplateEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<WhItemTemplateEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }


        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await whRepositoryManager.WhItemTemplateRepository.GetById(Id);
            if (item == null) return Result<WhItemTemplateDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            whRepositoryManager.WhItemTemplateRepository.Update(item);
            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhItemTemplateDto>.SuccessAsync(_mapper.Map<WhItemTemplateDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WhItemTemplateDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await whRepositoryManager.WhItemTemplateRepository.GetById(Id);
            if (item == null) return Result<WhItemTemplateDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;

            item.ModifiedBy = session.UserId;

            whRepositoryManager.WhItemTemplateRepository.Update(item);
            try
            {
                await whRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<WhItemTemplateDto>.SuccessAsync(_mapper.Map<WhItemTemplateDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<WhItemTemplateDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }

}



