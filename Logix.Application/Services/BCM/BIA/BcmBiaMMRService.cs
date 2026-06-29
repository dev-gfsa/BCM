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
    public class BcmBiaMMRService : GenericQueryService<BcmBiaMMR, BcmBiaMMRDto, BcmBiaMMR>, IBcmBiaMMRService //BiaMMR 
    {
        private readonly IBCMBIARepositoryManager _bCMBIARepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmBiaMMRService(IQueryRepository<BcmBiaMMR> queryRepository, IBCMBIARepositoryManager BIARepositoryManager, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            _bCMBIARepositoryManager = BIARepositoryManager;
            _mapper = mapper;
            this.session = session;
        }
        public async Task<IResult<BcmBiaMMRAddDto>> Add(BcmBiaMMRAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaMMRAddDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                var item = _mapper.Map<BcmBiaMMR>(entity);

                item.CreatedBy = session.UserId;
                item.CreatedOn = DateTime.UtcNow;

                var newEntity = await _bCMBIARepositoryManager.BcmBiaMMRRepository.AddAndReturn(item);

                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<BcmBiaMMRAddDto>(newEntity);


                return await Result<BcmBiaMMRAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {

                return await Result<BcmBiaMMRAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmBiaMMRAddFromBiaAssessmentDto>> AddFromBiaAssessment(BcmBiaMMRAddFromBiaAssessmentDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaMMRAddFromBiaAssessmentDto>.FailAsync($"Error in Add of: {GetType()}, the passed entity is NULL !!!.");

            try
            {
                //for (int i = 1; i < 4; i++)
                //{

                //}
                List<BcmBiaMMR> mmrs = new List<BcmBiaMMR>();

                mmrs.Add(new BcmBiaMMR
                {
                    Name = "MBCO",
                    Type = 1,
                    BcmBiaAssessmentId = entity.BcmBiaAssessmentId,
                    CreatedBy = session.UserId,
                    CreatedOn = DateTime.UtcNow
                });

                mmrs.Add(new BcmBiaMMR
                {
                    Name = "MTPD",
                    Type = 2,
                    BcmBiaAssessmentId = entity.BcmBiaAssessmentId,
                    CreatedBy = session.UserId,
                    CreatedOn = DateTime.UtcNow
                });

                mmrs.Add(new BcmBiaMMR
                {
                    Name = "RTO",
                    Type = 3,
                    BcmBiaAssessmentId = entity.BcmBiaAssessmentId,
                    CreatedBy = session.UserId,
                    CreatedOn = DateTime.UtcNow
                });

                mmrs.Add(new BcmBiaMMR
                {
                    Name = "RPO",
                    Type = 4,
                    BcmBiaAssessmentId = entity.BcmBiaAssessmentId,
                    CreatedBy = session.UserId,
                    CreatedOn = DateTime.UtcNow
                });

                //foreach (var mmr in mmrs)
                //{
                //    var item = _mapper.Map<BcmBiaMMR>(mmr);

                //    item.BcmBiaAssessmentId = entity.BcmBiaAssessmentId;
                //    item.CreatedBy = session.UserId;
                //    item.CreatedOn = DateTime.UtcNow;
                //    var newEntity = await _bCMBIARepositoryManager.BcmBiaMMRRepository.AddAndReturn(item);
                //}


                var newEntity = await _bCMBIARepositoryManager.BcmBiaMMRRepository.Addlist(mmrs);

                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);


                return await Result<BcmBiaMMRAddFromBiaAssessmentDto>.SuccessAsync("items added successfully " + mmrs.Count);
            }
            catch (Exception exc)
            {

                return await Result<BcmBiaMMRAddFromBiaAssessmentDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmBiaMMREditDto>> Update(BcmBiaMMREditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<BcmBiaMMREditDto>.FailAsync($"Error in {GetType()} : the passed entity IS NULL.");

            var item = await _bCMBIARepositoryManager.BcmBiaMMRRepository.GetById(entity.Id);

            if (item == null) return await Result<BcmBiaMMREditDto>.FailAsync($"--- there is no Data with this id: {entity.Id}---");

            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _mapper.Map(entity, item);

            _bCMBIARepositoryManager.BcmBiaMMRRepository.Update(item);

            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaMMREditDto>.SuccessAsync(_mapper.Map<BcmBiaMMREditDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<BcmBiaMMREditDto>.FailAsync($"EXP in Update at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaMMRRepository.GetById(Id);
            if (item == null) return Result<BcmBiaMMRDto>.Fail($"--- there is no Data with this id: {Id}---");
            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaMMRRepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaMMRDto>.SuccessAsync(_mapper.Map<BcmBiaMMRDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaMMRDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _bCMBIARepositoryManager.BcmBiaMMRRepository.GetById(Id);
            if (item == null) return Result<BcmBiaMMRDto>.Fail($"--- there is no Data with this id: {Id}---");

            item.IsDeleted = true;
            item.ModifiedOn = DateTime.UtcNow;
            item.ModifiedBy = session.UserId;

            _bCMBIARepositoryManager.BcmBiaMMRRepository.Update(item);
            try
            {
                await _bCMBIARepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmBiaMMRDto>.SuccessAsync(_mapper.Map<BcmBiaMMRDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<BcmBiaMMRDto>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }
    }
}
