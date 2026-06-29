using System.Collections.Generic;
using System.Linq.Expressions;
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
    public class BcmBiaAssessmentService : GenericQueryService<BcmBiaAssessment, BcmBiaAssessmentDto, BcmBiaAssessment>, IBcmBiaAssessmentService //BiaAssessment 
    {
        private readonly IBCMBIARepositoryManager _bCMBIARepositoryManager;
        private readonly IBCMMainRepositoryManager _bCMMainRepositoryManager;
        private readonly IBCMFrameworkRepositoryManager _bCMFrameworkRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmBiaAssessmentService(IQueryRepository<BcmBiaAssessment> queryRepository,
           IBCMMainRepositoryManager bCMMainRepositoryManager,
          IBCMFrameworkRepositoryManager bCMFrameworkRepositoryManager, IBCMBIARepositoryManager BIARepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMBIARepositoryManager = BIARepositoryManager;
            _mapper = mapper;
            this.session = session;
            this._bCMMainRepositoryManager = bCMMainRepositoryManager;
            this._bCMFrameworkRepositoryManager = bCMFrameworkRepositoryManager;
        }
        public async Task<IResult<BcmBiaAssessmentAddDto>> Add(BcmBiaAssessmentAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaAssessmentAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmBiaAssessment>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMBIARepositoryManager.BcmBiaAssessmentRepository.AddAndReturn(item);

                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBiaAssessmentAddDto>(newEntity);


                return await Result<BcmBiaAssessmentAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmBiaAssessmentAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }


        public async Task<IResult<BcmBiaAssessmentEditDto>> Update(BcmBiaAssessmentEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaAssessmentEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBIARepositoryManager.BcmBiaAssessmentRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmBiaAssessmentEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMBIARepositoryManager.BcmBiaAssessmentRepository.Update(item);

            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaAssessmentEditDto>.SuccessAsync(_mapper.Map<BcmBiaAssessmentEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBiaAssessmentEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaAssessmentRepository.GetById(Id);
            if (item == null) return Result<BcmBiaAssessmentDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaAssessmentRepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaAssessmentDto>.SuccessAsync(_mapper.Map<BcmBiaAssessmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaAssessmentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaAssessmentRepository.GetById(Id);
            if (item == null) return Result<BcmBiaAssessmentDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaAssessmentRepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaAssessmentDto>.SuccessAsync(_mapper.Map<BcmBiaAssessmentDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaAssessmentDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<IEnumerable<BIAStateGraphs>>> BIAStateGraphs(CancellationToken cancellationToken = default)
        {
            try
            {
                var BIAState = await _bCMMainRepositoryManager.BcmLookupDataRepository
                    .GetAll(u => u.IsDeleted == false && u.BcmLookupCategoryId == 28);

                var assment = await _bCMBIARepositoryManager.BcmBiaAssessmentRepository
                    .GetAll(x => x.IsDeleted == false);

                if (!BIAState.Any() || !assment.Any())
                    return await Result<IEnumerable<BIAStateGraphs>>.SuccessAsync(new List<BIAStateGraphs>(), "No records found");

                var result = BIAState
                    .GroupJoin(
                        assment,
                        s => s.Id,
                        a => a.BIAStateId,
                        (s, a) => new { s, numberrequest = a }
                    )
                    .Select(t => new BIAStateGraphs
                    {
                        Id = t.s.Id,
                        Name = t.s.Name,
                        Color = t.s.Color,
                        Count = t.numberrequest.Count()
                    })
                    .OrderByDescending(r => r.Count)
                    .ToList();

                return await Result<IEnumerable<BIAStateGraphs>>.SuccessAsync(result, "Records retrieved");
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<BIAStateGraphs>>.FailAsync(
                    $"EXP in Remove at ({GetType()}), Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}"
                );
            }

        }

        public async Task<IResult<IEnumerable<BIAClassGraphs>>> BIAClassGraphs(CancellationToken cancellationToken = default)
        {
            try
            {
                var BIAClass = await _bCMMainRepositoryManager.BcmLookupDataRepository
                    .GetAll(u => u.IsDeleted == false && u.BcmLookupCategoryId == 23);

                var assment = await _bCMBIARepositoryManager.BcmBiaAssessmentRepository
                    .GetAll(x => x.IsDeleted == false);

                if (!BIAClass.Any() || !assment.Any())
                    return await Result<IEnumerable<BIAClassGraphs>>.SuccessAsync(new List<BIAClassGraphs>(), "No records found");

                var result = BIAClass
                    .GroupJoin(
                        assment,
                        s => s.Id,
                        a => a.ProcessClassificationId,
                        (s, a) => new { s, numberrequest = a }
                    )
                    .Select(t => new BIAClassGraphs
                    {
                        Id = t.s.Id,
                        Name = t.s.Name,
                        Color = t.s.Color,
                        Count = t.numberrequest.Count()
                    })
                    .OrderByDescending(r => r.Count)
                    .ToList();

                return await Result<IEnumerable<BIAClassGraphs>>.SuccessAsync(result, "Records retrieved");
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<BIAClassGraphs>>.FailAsync(
                    $"EXP in Remove at ({GetType()}), Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}"
                );
            }
        }

        public async Task<IResult<IEnumerable<BIACategoryGraphs>>> BIACategoryGraphs(CancellationToken cancellationToken = default)
        {
            try
            {
                var BIACategory = await _bCMMainRepositoryManager.BcmLookupDataRepository
                    .GetAll(u => u.IsDeleted == false && u.BcmLookupCategoryId == 30);

                var assment = await _bCMBIARepositoryManager.BcmBiaAssessmentRepository
                    .GetAll(x => x.IsDeleted == false);

                if (!BIACategory.Any() || !assment.Any())
                    return await Result<IEnumerable<BIACategoryGraphs>>.SuccessAsync(new List<BIACategoryGraphs>(), "No records found");

                var result = BIACategory
                    .GroupJoin(
                        assment,
                        s => s.Id,
                        a => a.BIACategoryId,
                        (s, a) => new { s, numberrequest = a }
                    )
                    .Select(t => new BIACategoryGraphs
                    {
                        Id = t.s.Id,
                        Name = t.s.Name,
                        Color = t.s.Color,
                        Count = t.numberrequest.Count()
                    })
                    .OrderByDescending(r => r.Count)
                    .ToList();

                return await Result<IEnumerable<BIACategoryGraphs>>.SuccessAsync(result, "Records retrieved");
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<BIACategoryGraphs>>.FailAsync(
                    $"EXP in Remove at ({GetType()}), Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}"
                );
            }
        }

        public async Task<IResult<IEnumerable<BIADepartmentGraphs>>> BIADepartmentGraphs(CancellationToken cancellationToken = default)
        {
            try
            {
                var BIADepartment = await _bCMFrameworkRepositoryManager.BcmDepartmentRepository
                    .GetAll(u => u.IsDeleted == false);

                var assment = await _bCMBIARepositoryManager.BcmBiaAssessmentRepository
                    .GetAll(x => x.IsDeleted == false);

                if (!BIADepartment.Any() || !assment.Any())
                    return await Result<IEnumerable<BIADepartmentGraphs>>.SuccessAsync(new List<BIADepartmentGraphs>(), "No records found");

                var result = BIADepartment
                    .GroupJoin(
                        assment,
                        s => s.Id,
                        a => a.BcmDepartmentId,
                        (s, a) => new { s, numberrequest = a }
                    )
                    .Select(t => new BIADepartmentGraphs
                    {
                        Id = t.s.Id,
                        Name = t.s.Name,

                        Count = t.numberrequest.Count()
                    })
                    .OrderByDescending(r => r.Count)
                    .ToList();

                return await Result<IEnumerable<BIADepartmentGraphs>>.SuccessAsync(result, "Records retrieved");
            }
            catch (Exception exp)
            {
                return await Result<IEnumerable<BIADepartmentGraphs>>.FailAsync(
                    $"EXP in Remove at ({GetType()}), Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}"
                );
            }
        }

       
        
    }
}
