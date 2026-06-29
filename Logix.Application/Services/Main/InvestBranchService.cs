using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Interfaces.IServices.WA;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Services.Main
{
    public class InvestBranchService : GenericQueryService<InvestBranch, InvestBranchDto, InvestBranchVw>, IInvestBranchService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;

        private readonly IMapper _mapper;
        private readonly ISessionHelper _session;
        private readonly IWhatsappBusinessService waService;
        private readonly ILocalizationService localization;

        public InvestBranchService(IQueryRepository<InvestBranch> queryRepository, IMainRepositoryManager mainRepositoryManager, IMapper mapper, ISessionHelper session, IWhatsappBusinessService waService, ILocalizationService localization) : base(queryRepository, mapper)
        {
            this._mainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;

            this._session = session;
            this.waService = waService;

            this.localization = localization;
        }

        public async Task<IResult<InvestBranchDto>> Add(InvestBranchDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<InvestBranchDto>.FailAsync($"{localization.GetMessagesResource("AddNullEntity")}");

            try
            {
                if (entity.Auto || string.IsNullOrEmpty(entity.BranchCode))
                {
                    //make branch code = max(BranchCode)+1
                    var allBranches = await _mainRepositoryManager.InvestBranchRepository.GetAll();
                    allBranches = allBranches.Where(b => b.Isdel == false && b.FacilityId == entity.FacilityId);
                    var maxBranchCode = Convert.ToInt32(allBranches.Max(b => b.BranchCode)) + 1;
                    entity.BranchCode = maxBranchCode.ToString();
                }
                else
                {
                    //check if code is already exist
                    var branch = await _mainRepositoryManager.InvestBranchRepository.GetOne(b => b.BranchCode == entity.BranchCode && b.FacilityId == entity.FacilityId);
                    if (branch != null)
                        return await Result<InvestBranchDto>.FailAsync($"{localization.GetResource1("NumberExists")}");
                }
                entity.UserId = _session.UserId;

                var item = _mapper.Map<InvestBranch>(entity);
                var newEntity = await _mainRepositoryManager.InvestBranchRepository.AddAndReturn(item);

                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var entityMap = _mapper.Map<InvestBranchDto>(newEntity);

                return await Result<InvestBranchDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                return await Result<InvestBranchDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<InvestBranchDto>> Update(InvestBranchDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<InvestBranchDto>.FailAsync($"Error in {this.GetType()} : the passed entity IS NULL.");

            var item = await _mainRepositoryManager.InvestBranchRepository.GetById(entity.BranchId);

            if (item == null) return await Result<InvestBranchDto>.FailAsync($"--- there is no Data with this id: {entity.BranchId}---");

            if (string.IsNullOrEmpty(entity.BranchCode))
            {
                entity.BranchCode = item.BranchCode;
            }
            else
            {
                var branch = await _mainRepositoryManager.InvestBranchRepository.GetOne(b => b.BranchCode == entity.BranchCode && b.BranchId != entity.BranchId && b.FacilityId == entity.FacilityId);
                if (branch != null)
                    return await Result<InvestBranchDto>.FailAsync($"{localization.GetResource1("NumberExists")}");
            }
            entity.UserId = _session.UserId;

            _mapper.Map(entity, item);

            _mainRepositoryManager.InvestBranchRepository.Update(item);

            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<InvestBranchDto>.SuccessAsync(_mapper.Map<InvestBranchDto>(item), "Item updated successfully");
            }
            catch (Exception exp)
            {
                Console.WriteLine($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
                return await Result<InvestBranchDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            var item = await _mainRepositoryManager.InvestBranchRepository.GetById(Id);
            if (item == null) return Result<InvestBranchDto>.Fail($"{localization.GetMessagesResource("NoIdInDelete")}");
            item.Isdel = true;
            //item.ModifiedOn = DateTime.UtcNow;
            item.UserId = _session.UserId;
            _mainRepositoryManager.InvestBranchRepository.Update(item);
            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<InvestBranchDto>.SuccessAsync(_mapper.Map<InvestBranchDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<InvestBranchDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            var item = await _mainRepositoryManager.InvestBranchRepository.GetById(Id);
            if (item == null) return Result<InvestBranchDto>.Fail($"{localization.GetMessagesResource("NoIdInDelete")}");
            item.Isdel = true;
            //item.ModifiedOn = DateTime.UtcNow;
            item.UserId = _session.UserId;
            _mainRepositoryManager.InvestBranchRepository.Update(item);
            try
            {
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<InvestBranchDto>.SuccessAsync(_mapper.Map<InvestBranchDto>(item), " record removed");
            }
            catch (Exception exp)
            {
                return await Result<InvestBranchDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

    }
}
