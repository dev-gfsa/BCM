using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.BCM.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.BCM.Main;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Main;

namespace Logix.Application.Services.BCM.Main
{
    internal class BcmNotificationService : GenericQueryService<BcmNotification, BcmNotificationDto, BcmNotification>, IBcmNotificationService
    {
        private readonly IBCMMainRepositoryManager _mainRepositoryManager;
        private readonly IMainRepositoryManager mainRepository;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public BcmNotificationService(IQueryRepository<BcmNotification> queryRepository, IBCMMainRepositoryManager bCMMainRepositoryManager, IMainRepositoryManager mainRepositoryManager, ISessionHelper sessionHelper, IMapper mapper) : base(queryRepository, mapper)
        {
            this.mainRepository = mainRepositoryManager;
            this._mainRepositoryManager = bCMMainRepositoryManager;
            this._mapper = mapper;
            this.session = sessionHelper;
        }

        public async Task<IResult<BcmNotificationAddDto>> Add(BcmNotificationAddDto entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = _mapper.Map<BcmNotification>(entity);
                var res = await mainRepository.SysUserRepository.GetOne(x => x.UserId == x.FacilityId);

                if (res == null)
                {
                    return await Result<BcmNotificationAddDto>.FailAsync("The official has not been found");

                }

                //var notification = new BcmNotification
                //{
                //    UserId= res.UserId,
                //    CreatedBy=item.UserId,
                //    CreatedOn=DateTime.Now,
                //    MsgTxt=entity.MsgTxt,
                //    Url=entity.Url,
                //    IsRead=false,
                //    ActivityLogId=session.UserId,
                //};
                item.IsRead = false;
                item.CreatedOn = DateTime.Now;
                item.CreatedBy = session.UserId;
                item.UserId = session.UserId;
                item.ActivityLogId = res.UserId;


                var Additem = await _mainRepositoryManager.BcmNotificationRepository.AddAndReturn(item);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmNotificationAddDto>.SuccessAsync(_mapper.Map<BcmNotificationAddDto>(Additem), "item added successfully");

            }
            catch (Exception exc)
            {
                return await Result<BcmNotificationAddDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<BcmNotificationDto>> Read(long Id, CancellationToken cancellationToken = default)
        {
            var reasult = await _mainRepositoryManager.BcmNotificationRepository.GetById(Id);
            if (reasult == null) return await Result<BcmNotificationDto>.FailAsync("not found data id");
            try
            {
                reasult.IsRead = true;
                _mainRepositoryManager.BcmNotificationRepository.Update(reasult);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<BcmNotificationDto>.SuccessAsync(_mapper.Map<BcmNotificationDto>(reasult));
            }
            catch (Exception exc)
            {
                return await Result<BcmNotificationDto>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }

        public async Task<IResult<string>> ReadAll(List<long> Idis, CancellationToken cancellationToken = default)
        {


            try
            {
                foreach (long item in Idis)
                {
                    var itemUpdate = await _mainRepositoryManager.BcmNotificationRepository.GetOne(x => x.Id == item);
                    itemUpdate.IsRead = true;
                    itemUpdate.ReadDate = DateTime.Now;

                    _mainRepositoryManager.BcmNotificationRepository.Update(itemUpdate);
                    await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);


                }

                return await Result<string>.SuccessAsync("Sccessed update");

            }
            catch (Exception exc)
            {
                return await Result<string>.FailAsync($"EXP in {GetType()}, Meesage: {exc.Message}");
            }

        }
    }
}
