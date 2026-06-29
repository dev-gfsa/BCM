using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.BIA;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.BIA;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.BIA;

namespace Logix.Application.Services.BCM.BIA
{
    public class BcmBiaBFCategoryService : GenericQueryService<BcmBiaBFCategory, BcmBiaBFCategoryDto, BcmBiaBFCategory>, IBcmBiaBFCategoryService
    {
        private readonly IBCMBIARepositoryManager _bCMBIARepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper _session;
        private readonly IQueryRepository<BcmBiaBFCategory> _queryRepository;

        public BcmBiaBFCategoryService(
            IQueryRepository<BcmBiaBFCategory> queryRepository,
            IBCMBIARepositoryManager bIARepositoryManager,
            IMapper mapper,
            ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMBIARepositoryManager = bIARepositoryManager;
            _mapper = mapper;
            _session = session;
            _queryRepository = queryRepository;
        }

        
        public async Task<IResult<BcmBiaBFCategoryAddDto>> Add(BcmBiaBFCategoryAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null)
                return await Result<BcmBiaBFCategoryAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmBiaBFCategory>(entity);
                item.CreatedBy = _session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMBIARepositoryManager.BcmBiaBFCategoryRepository.AddAndReturn(item);
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBiaBFCategoryAddDto>(newEntity);
                return await Result<BcmBiaBFCategoryAddDto>.SuccessAsync(entityMap, "Item added successfully");
            }
            catch (Exception exc)
            {
                return await Result<BcmBiaBFCategoryAddDto>.FailAsync($"EXP in {GetType()}, Message: {exc.Message}");
            }
        }

        public async Task<IResult<BcmBiaBFCategoryEditDto>> Update(BcmBiaBFCategoryEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null)
                return await Result<BcmBiaBFCategoryEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBIARepositoryManager.BcmBiaBFCategoryRepository.GetById(entity.Id);
            if (item == null)
                return await Result<BcmBiaBFCategoryEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = _session.UserId;
            _mapper.Map(entity, item);

            _bCMBIARepositoryManager.BcmBiaBFCategoryRepository.Update(item);

            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmBiaBFCategoryEditDto>.SuccessAsync(_mapper.Map<BcmBiaBFCategoryEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBiaBFCategoryEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

       
        public async Task<IResult<BcmBiaBFCategoryEditOptionListDto>> UpdateOptionList(BcmBiaBFCategoryEditOptionListDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null)
                return await Result<BcmBiaBFCategoryEditOptionListDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBIARepositoryManager.BcmBiaBFCategoryRepository.GetById(entity.Id);
            if (item == null)
                return await Result<BcmBiaBFCategoryEditOptionListDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = _session.UserId;
            _mapper.Map(entity, item);

            _bCMBIARepositoryManager.BcmBiaBFCategoryRepository.Update(item);

            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmBiaBFCategoryEditOptionListDto>.SuccessAsync(_mapper.Map<BcmBiaBFCategoryEditOptionListDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBiaBFCategoryEditOptionListDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

       
        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaBFCategoryRepository.GetById(Id);
            if (item == null)
                return Result<BcmBiaBFCategoryDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = _session.UserId;

            _bCMBIARepositoryManager.BcmBiaBFCategoryRepository.Update(item);

            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmBiaBFCategoryDto>.SuccessAsync(_mapper.Map<BcmBiaBFCategoryDto>(item), "Record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaBFCategoryDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        
        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaBFCategoryRepository.GetById(Id);
            if (item == null)
                return Result<BcmBiaBFCategoryDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = _session.UserId;

            _bCMBIARepositoryManager.BcmBiaBFCategoryRepository.Update(item);

            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<BcmBiaBFCategoryDto>.SuccessAsync(_mapper.Map<BcmBiaBFCategoryDto>(item), "Record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaBFCategoryDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

      
        public async Task<IResult<IEnumerable<BcmBiaBFCategoryVW>>> GetAllBFCategory(Expression<Func<BcmBiaBFCategoryDto, bool>> expression, string includes, CancellationToken cancellationToken = default)
        {
            try
            {
                var mapExpr = _mapper.Map<Expression<Func<BcmBiaBFCategory, bool>>>(expression);
                var items = await _queryRepository.GetAll(mapExpr, includes);

                if (items == null || !items.Any())
                    return await Result<IEnumerable<BcmBiaBFCategoryVW>>.FailAsync("No Data Found");

                var itemMap = _mapper.Map<IEnumerable<BcmBiaBFCategoryDto>>(items);
                var category = itemMap.ToList();

                var bfOptions = (await _bCMBIARepositoryManager.BcmBiaBFOptionRepository.GetAll(p => p.IsDeleted == false)).ToList();
                var bfOptionDetails = (await _bCMBIARepositoryManager.BcmBiaBFOptionDetailRepository.GetAll(p => p.IsDeleted == false)).ToList();

                var mapResult = category.GroupJoin(
                    bfOptions,
                    c => c.Id,
                    o => o.BcmBiaBFCategoryId,
                    (c, o) => new
                    {
                        Category = c,
                        BFOptions = o
                    }
                ).Select(g => new BcmBiaBFCategoryVW
                {
                    Id = g.Category.Id,
                    Name = g.Category.Name,
                    Description = g.Category.Description,
                    Optionname = g.Category.OptionList?.Name,
                    BFOptionDto = g.BFOptions.Join(
                        bfOptionDetails,
                        fo => fo.Id,
                        d => d.BcmBiaBFOptionId,
                        (fo, d) => new { fo, d }
                    )
                    .Where(x => !string.IsNullOrEmpty(x.d.Answer)) 
                    .Select(x => new BcmBiaBFOptionvw
                    {
                        Name = x.fo.Name,
                        Description = x.fo.Description,
                        answer = x.d.Answer
                    })
                    .ToList()
                }).ToList();

                return await Result<IEnumerable<BcmBiaBFCategoryVW>>.SuccessAsync(mapResult.AsEnumerable(), "Records retrieved successfully");
            }
            catch (Exception exc)
            {
                return await Result<IEnumerable<BcmBiaBFCategoryVW>>.FailAsync($"Exception in {GetType()}, Message: {exc.Message}");
            }
        }
    }
}