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
    public class BcmBiaImpactService : GenericQueryService<BcmBiaImpact, BcmBiaImpactDto, BcmBiaImpact>, IBcmBiaImpactService //BiaImpact 
    {
        private readonly IBCMBIARepositoryManager _bCMBIARepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmBiaImpactService(IQueryRepository<BcmBiaImpact> queryRepository, IBCMBIARepositoryManager BIARepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMBIARepositoryManager = BIARepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmBiaImpactAddDto>> Add(BcmBiaImpactAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaImpactAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmBiaImpact>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMBIARepositoryManager.BcmBiaImpactRepository.AddAndReturn(item);

                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBiaImpactAddDto>(newEntity);


                return await Result<BcmBiaImpactAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmBiaImpactAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmBiaImpactEditDto>> Update(BcmBiaImpactEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaImpactEditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBIARepositoryManager.BcmBiaImpactRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmBiaImpactEditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMBIARepositoryManager.BcmBiaImpactRepository.Update(item);

            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaImpactEditDto>.SuccessAsync(_mapper.Map<BcmBiaImpactEditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBiaImpactEditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaImpactRepository.GetById(Id);
            if (item == null) return Result<BcmBiaImpactDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaImpactRepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaImpactDto>.SuccessAsync(_mapper.Map<BcmBiaImpactDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaImpactDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaImpactRepository.GetById(Id);
            if (item == null) return Result<BcmBiaImpactDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaImpactRepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaImpactDto>.SuccessAsync(_mapper.Map<BcmBiaImpactDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaImpactDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<string>> UpdateDisruptionImpact(List<DisruptionImpact> entity, CancellationToken cancellationToken = default)
        {
            if (entity.Count< 0) return await Result<string>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);
                foreach (var parent in entity)
                {
                    foreach (var item1 in parent.BcmBiaImpact)
                    {
                        var item = await _bCMBIARepositoryManager.BcmBiaImpactRepository.GetOneImpact(imp => imp.Id == item1.Id && imp.BcmBiaAssessmentId == item1.BcmBiaAssessmentId
                        && imp.BcmBiaImpactCriteriaId == item1.BcmBiaImpactCriteriaId
                        && imp.BcmBiaImpactPeriodId == item1.BcmBiaImpactPeriodId && imp.IsDeleted == false);

                        if (item==null)
                        {

                            var additem = new BcmBiaImpact
                            {
                                BcmBiaPeriodImpactId = item1.BcmBiaPeriodImpactId,
                                BcmBiaImpactPeriodId = item1.BcmBiaImpactPeriodId,
                                BcmBiaImpactCriteriaId = item1.BcmBiaImpactCriteriaId,
                                BcmBiaAssessmentId = item1.BcmBiaAssessmentId,
                               IsDeleted=false,
                                CreatedBy= session.UserId,
                                CreatedOn= DateTime.UtcNow
                            };

                            

                             await _bCMBIARepositoryManager.BcmBiaImpactRepository.Add(additem);

                            await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                        }
                        else
                        {   
                            item.ModifiedOn = DateTime.UtcNow;
                            item.ModifiedBy = session.UserId;
                            item.BcmBiaPeriodImpactId = item1.BcmBiaPeriodImpactId;

                            _bCMBIARepositoryManager.BcmBiaImpactRepository.Update(item);


                            


                            await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                        }
                    }
                }
                await _bCMBIARepositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);

                return await Result<string>.SuccessAsync("updated successfully", "list updated successfully");
            }
            catch (Exception exp)
            {
                await _bCMBIARepositoryManager.UnitOfWork.RollbackTransactionAsync(cancellationToken);
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<string>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
