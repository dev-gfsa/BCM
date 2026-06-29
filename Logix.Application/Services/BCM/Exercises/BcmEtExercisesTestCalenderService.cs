using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Exercises;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Excersise;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Excersise;
using Logix.Domain.BCM.Exercises;

namespace Logix.Application.Services.BCM.Excersise
{
    public class BcmEtExercisesTestCalenderService : GenericQueryService<BcmEtExercisesTestCalender, BcmEtExercisesTestCalenderDto, BcmEtExercisesTestCalenderVw>, IBcmEtExercisesTestCalenderService
    {
        private readonly IBCMExercisesManagerRepository _repositoryManager;
        private readonly IMapper _mapper;
        private readonly IQueryRepository<BcmEtExercisesTestCalender> _queryRepository;
        private readonly ISessionHelper session;
        public BcmEtExercisesTestCalenderService(IQueryRepository<BcmEtExercisesTestCalender> queryRepository, IBCMExercisesManagerRepository bCMExcersiseManagerRepository, IMapper mapper, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._repositoryManager = bCMExcersiseManagerRepository;
            this._mapper = mapper;
            this.session = session;
            this._queryRepository = queryRepository;
        }

        public Task<IResult<BcmEtExercisesTestCalenderAddDto>> Add(BcmEtExercisesTestCalenderAddDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<string>> CalenderAdd(CalenderAdd obj, CancellationToken cancellationToken = default)
        {
            await _repositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                List<BcmEtTimeExercisesTestCalenderAddDto> listItem = new List<BcmEtTimeExercisesTestCalenderAddDto>();
                var item = new BcmEtExercisesTestCalender()
                {
                    PlanToTestid = obj.PlanToTestid,
                    TestCalenderType = obj.TestCalenderType,
                    Frquency = obj.Frquency,
                    //Name = obj.Name,
                    ExerciseId = obj.ExerciseId,
                    CreatedBy = session.UserId,
                    CreatedOn = DateTime.UtcNow,
                    IsDeleted = false

                };

                var result = await _repositoryManager.BcmEtExercisesTestCalenderRepository.AddAndReturn(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                if (result.Id <= 0)
                {
                    return await Result<string>.FailAsync($" faild add Calendar");
                }
                int ceh = 0;
                List<BcmEtTimeExercisesTestCalender> InsertList = new List<BcmEtTimeExercisesTestCalender>();

                foreach (var itme in obj.TemsList)
                {
                    var itemAdd = _mapper.Map<BcmEtTimeExercisesTestCalender>(itme);

                    itemAdd.CreatedBy = session.UserId;
                    itemAdd.CreatedOn = DateTime.UtcNow;
                    itemAdd.ExercisesTestCalenderId = result.Id;
                    itemAdd.IsDeleted = false;


                    InsertList.Add(itemAdd);

                }
                var listAdd = _repositoryManager.BcmEtTimeExercisesTestCalenderRepository.Addlist(InsertList);

                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                await _repositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);
                if (listAdd == null) { return await Result<string>.FailAsync($"faild add Calendar"); }


                return await Result<string>.SuccessAsync($" Successfully add Calendar");






            }
            catch (Exception ex)
            {
                await _repositoryManager.UnitOfWork.RollbackTransactionAsync(cancellationToken);
                return await Result<string>.FailAsync($"{ex.Message}");
            }
        }

        public async Task<IResult<string>> CalendarEdit(CalenderEdit obj, CancellationToken cancellationToken = default)
        {
            var item = await _repositoryManager.BcmEtExercisesTestCalenderRepository
                .GetOne(c => c.IsDeleted == false && c.Id == obj.Id);

            if (item == null)
            {
                return await Result<string>.FailAsync($"There is no data with identifier: {obj.Id}");
            }

            long ch = 0;
            var editList = new List<BcmEtTimeExercisesTestCalender>();
            var AddList = new List<BcmEtTimeExercisesTestCalender>();

            foreach (var editItem in obj.TemsList)
            {
                if (editItem.Id != 0)
                {


                    var itemToUpdate = await _repositoryManager.BcmEtTimeExercisesTestCalenderRepository
                        .GetOne(c => c.IsDeleted == false && c.Id == editItem.Id && c.ExercisesTestCalenderId == item.Id);

                    if (itemToUpdate == null)
                    {
                        ch = editItem.Id;
                        break;
                    }

                    _mapper.Map(editItem, itemToUpdate);
                    itemToUpdate.ModifiedBy = session.UserId;
                    itemToUpdate.ModifiedOn = DateTime.UtcNow;
                    itemToUpdate.ExercisesTestCalenderId = item.Id;
                    editList.Add(itemToUpdate);
                }
                else
                {


                    var itemAdd = _mapper.Map<BcmEtTimeExercisesTestCalender>(editItem);

                    itemAdd.CreatedBy = session.UserId;
                    itemAdd.CreatedOn = DateTime.UtcNow;
                    itemAdd.ExercisesTestCalenderId = obj.Id;
                    itemAdd.IsDeleted = false;


                    AddList.Add(itemAdd);
                }


            }

            if (ch > 0)
            {
                return await Result<string>.FailAsync($"Failed to edit calendar because Time ID not found: {ch}");
            }

            await _repositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                // تحديث معلومات التقويم
                item.PlanToTestid = obj.PlanToTestid;
                item.TestCalenderType = obj.TestCalenderType;
                item.Frquency = obj.Frquency;
                //item.Name = obj.Name;
                item.ExerciseId = obj.ExerciseId;
                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.UtcNow;

                _repositoryManager.BcmEtExercisesTestCalenderRepository.Update(item);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                // تحديث العناصر الفرعية (TemsList)
                _repositoryManager.BcmEtTimeExercisesTestCalenderRepository.UpdateAll(editList);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                // اظافة العناصر الفرعية (TemsList)
                await _repositoryManager.BcmEtTimeExercisesTestCalenderRepository.Addlist(AddList);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                await _repositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);

                return await Result<string>.SuccessAsync($"Successfully edited calendar ");
            }
            catch (Exception ex)
            {
                await _repositoryManager.UnitOfWork.RollbackTransactionAsync(cancellationToken);
                return await Result<string>.FailAsync($"Failed to edit calendar: {ex.Message}");
            }
        }

        public async Task<IResult<List<CalenderList>>> GetAllCalender(CancellationToken cancellationToken = default)
        {


            try
            {
                var calenders = await _repositoryManager.BcmEtExercisesTestCalenderRepository.GetAllCalender();
                return await Result<List<CalenderList>>.SuccessAsync(calenders);



            }
            catch (Exception ex)
            {
                return await Result<List<CalenderList>>.FailAsync($"Exiption ({GetType}) not found {ex.Message}list");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {

            var result = await _repositoryManager.BcmEtExercisesTestCalenderRepository.GetById(Id);
            if (result == null) return await Result<BcmEtCheckListItemDto>.FailAsync($"There is no data that has this identifier : {Id}");


            try
            {
                result.ModifiedBy = session.UserId;
                result.ModifiedOn = DateTime.UtcNow;
                result.IsDeleted = true;
                _repositoryManager.BcmEtExercisesTestCalenderRepository.Update(result);
                await _repositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                return await Result<IResult>.SuccessAsync($"succeeded Deleted ");


            }
            catch (Exception exp)
            {
                return await Result<string>.FailAsync($"EXP in Remove at ( {GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<List<CalenderList>>> SearchCalender(BcmEtCalenderFilterDto filter, CancellationToken cancellationToken = default)
        {
            List<CalenderList> calenderList = new List<CalenderList>();

            try
            {
                var time = await _repositoryManager.BcmEtTimeExercisesTestCalenderRepository.GetAll(a => a.IsDeleted == false

                    && (filter.Q1 == null | a.Q1 == filter.Q1) && (filter.Q2 == null || a.Q2 == filter.Q2) && (filter.Q4 == null || a.Q4 == filter.Q4) && (filter.Q3 == null || a.Q3 == filter.Q3));
                var timeresult = time.AsQueryable().ToList();

                if (!string.IsNullOrEmpty(filter.Year))
                {
                    timeresult = timeresult.Where(c => long.Parse(c.Year) >= long.Parse(filter.Year)).ToList();
                }

                var timeid = timeresult.Select(a => a.ExercisesTestCalenderId).ToList();

                var calenders = await _repositoryManager.BcmEtExercisesTestCalenderRepository.GetAllCalender();


                var las = calenders.Where(c => c.IsDeleted == false
                && (filter.Frquency == 0 || c.Frquency == filter.Frquency)
                 //&& (string.IsNullOrEmpty(filter.Name) || c.Name.Contains(filter.Name))
                  && (filter.TestCalenderType == 0 || c.TestCalenderType == filter.TestCalenderType)
                   && (string.IsNullOrEmpty(filter.PlanToTestid) || c.PlanToTestid.Contains(filter.PlanToTestid))
                    && (filter.ExerciseId == 0 || c.ExerciseId == filter.ExerciseId)
                    && (timeid.Contains(c.Id))).ToList();







                return await Result<List<CalenderList>>.SuccessAsync(las, "succeeded get item");



            }
            catch (Exception ex)
            {
                return await Result<List<CalenderList>>.FailAsync($"Exiption ({GetType}) not{calenderList} found {ex.Message}list");
            }
        }

        public Task<IResult<BcmEtExercisesTestCalenderEditDto>> Update(BcmEtExercisesTestCalenderEditDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<List<BcmPlanTestVw>>> GetPlanTestVw(CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _queryRepository.GetAllFrom<BcmPlanTestVw>();


                return await Result<List<BcmPlanTestVw>>.SuccessAsync(item.ToList(), "records retrieved");

            }
            catch (Exception ex)
            {
                return await Result<List<BcmPlanTestVw>>.FailAsync($"Expiation ({GetType}) not found {ex.Message}list");
            }


        }
    }
}
