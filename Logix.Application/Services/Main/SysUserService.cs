using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IRepositories.BCM;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;
using Logix.Domain.BCM.Main;
using Logix.Domain.Main;

namespace Logix.Application.Services.Main
{
    public class SysUserService : GenericQueryService<SysUser, SysUserDto, SysUserVw>, ISysUserService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        private readonly ILocalizationService localization;
        private readonly IBCMMainRepositoryManager _CMainrepositoryManager;
        private readonly string wwwroot = "wwwroot\\";
        private string path = "images\\imagesprofile";
        private readonly string[] allowedFileExtensions = new string[] { ".jpg", ".jpeg", ".png" };

        public SysUserService(IQueryRepository<SysUser> queryRepository,
            IMapper mapper,
            IMainRepositoryManager mainRepositoryManager,
             IBCMMainRepositoryManager _CMainrepositoryManager,
            ISessionHelper session,
            ILocalizationService localization
            ) : base(queryRepository, mapper)
        {
            this._mainRepositoryManager = mainRepositoryManager;
            this._mapper = mapper;
            this.session = session;
            this.localization = localization;
            this._CMainrepositoryManager = _CMainrepositoryManager;
        }

        public async Task<IResult<SysUserAddDto>> Add(SysUserAddDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysUserAddDto>.FailAsync($"{localization.GetMessagesResource("AddNullEntity")}");
            try
            {
                entity.CreatedBy = session.UserId;
                if (entity.Photo != null && entity.Photo.Length > 0)
                {
                    if (allowedFileExtensions.Contains(entity.Photo.FileName.Substring(entity.Photo.FileName.LastIndexOf('.'))))
                    {
                        var filePath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "_" + entity.Photo.FileName);
                        entity.UserPhoto = filePath;

                        path = wwwroot + path;
                        filePath = wwwroot + filePath;

                        if (!Directory.Exists(path))
                            Directory.CreateDirectory(path);

                        using (var stream = System.IO.File.Create(filePath))
                        {
                            await entity.Photo.CopyToAsync(stream);
                        }

                        var empl = await _mainRepositoryManager.SysUserRepository.GetOne(x => x.UserId == session.UserId);

                        var userset = await _mainRepositoryManager.SysUserRepository.GetOne(x => x.UserId == x.FacilityId);

                        string message = "قام باظافة مستخدم";


                        var notification = new BcmNotification()
                        {
                            MsgTxt = "قام" + empl.UserFullname + message,
                            UserId = session.UserId,
                            ActivityLogId = userset.UserId,
                            CreatedBy = session.UserId,
                            CreatedOn = DateTime.Now,

                        };

                        //notification.MsgTxt = "قام" + empl.UserFullname + approv;
                        //notification.UserId = session.UserId;
                        //notification.ActivityLogId = userset.UserId;
                        //notification.CreatedBy = session.UserId;
                        //notification.CreatedOn = DateTime.Now;




                        var adduaer = await _CMainrepositoryManager.BcmNotificationRepository.AddAndReturn(notification);
                        await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);
                    }
                    else
                    {
                        return await Result<SysUserAddDto>.FailAsync($"EXP in {GetType()}, Message: allowed File Extensions are {string.Join(", ", allowedFileExtensions)}");
                    }
                }

                string add = await _mainRepositoryManager.StoredProceduresRepository.AddUserByProcedure(entity);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var newEntity = await _mainRepositoryManager.SysUserRepository.GetOne(u => u.UserId == Convert.ToInt64(add));
                var entityMap = _mapper.Map<SysUserAddDto>(newEntity);

                return await Result<SysUserAddDto>.SuccessAsync(entityMap, "item added successfully");
            }
            catch (Exception exc)
            {
                return await Result<SysUserAddDto>.FailAsync($"EXP in {this.GetType()}, Meesage: {exc.Message}");
            }
        }

        public async Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            try
            {
                var item = await _mainRepositoryManager.SysUserRepository.GetById(Id);
                if (item == null) return Result<SysUserDto>.Fail($"{localization.GetMessagesResource("NoIdInDelete")}");


                item.ModifiedBy = session.UserId;
                item.ModifiedOn = DateTime.Now;
                item.IsDeleted = true;
                item.Isdel = true;

                _mainRepositoryManager.SysUserRepository.Update(item);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                return await Result<SysUserDto>.SuccessAsync(_mapper.Map<SysUserDto>(item), localization.GetMessagesResource("success"));
            }
            catch (Exception exp)
            {
                return await Result<SysUserDto>.FailAsync($"EXP in Remove at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task<IResult<SysUserEditDto>> Update(SysUserEditDto entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) return await Result<SysUserEditDto>.FailAsync(localization.GetMessagesResource("NoIdInUpdate"));
            var user = await _mainRepositoryManager.SysUserRepository.GetOne(x => x.UserId == entity.UserId && x.Isdel == false);
            try
            {
                entity.ModifiedBy = session.UserId;

                if (entity.Photo != null && entity.Photo.Length > 0)
                {
                    if (allowedFileExtensions.Contains(entity.Photo.FileName.Substring(entity.Photo.FileName.LastIndexOf('.'))))
                    {
                        var filePath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "_" + entity.Photo.FileName);
                        entity.UserPhoto = filePath;

                        path = wwwroot + path;
                        filePath = wwwroot + filePath;

                        if (!Directory.Exists(path))
                            Directory.CreateDirectory(path);

                        using (var stream = System.IO.File.Create(filePath))
                        {
                            await entity.Photo.CopyToAsync(stream);
                        }
                    }
                    else
                    {
                        return await Result<SysUserEditDto>.FailAsync($"EXP in {GetType()}, Message: allowed File Extensions are {string.Join(", ", allowedFileExtensions)}");
                    }
                }
                else
                {
                    entity.UserPhoto = user.UserPhoto;
                }

                //string add = await _mainRepositoryManager.SysUserRepository.EditByProcedure(entity);
                string add = await _mainRepositoryManager.StoredProceduresRepository.EditUserByProcedure(entity);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                var newEntity = await _mainRepositoryManager.SysUserRepository.GetOne(u => u.UserId == entity.UserId);
                var entityMap = _mapper.Map<SysUserEditDto>(newEntity);

                return await Result<SysUserEditDto>.SuccessAsync(entityMap);
            }
            catch (Exception exp)
            {
                return await Result<SysUserEditDto>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        public async Task<IResult<string>> UpdetProfile(SysUserEditprofilDto entity, CancellationToken cancellationToken = default)
        {
            var user = await _mainRepositoryManager.SysUserRepository.GetOne(x => x.UserId == entity.Id && x.Isdel == false);

            if (user == null) return await Result<string>.FailAsync(localization.GetMessagesResource("NoIdInUpdate"));
            if (entity.Photo != null && entity.Photo.Length > 0)
            {
                if (allowedFileExtensions.Contains(entity.Photo.FileName.Substring(entity.Photo.FileName.LastIndexOf('.'))))
                {
                    var filePath = Path.Combine(path, DateTime.UtcNow.Ticks.ToString() + "_" + entity.Photo.FileName);
                    user.UserPhoto = filePath;

                    path = wwwroot + path;
                    filePath = wwwroot + filePath;

                    if (!Directory.Exists(path))
                        Directory.CreateDirectory(path);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        await entity.Photo.CopyToAsync(stream);
                    }
                }
                else
                {
                    return await Result<string>.FailAsync($"EXP in {GetType()}, Message: allowed File Extensions are {string.Join(", ", allowedFileExtensions)}");
                }
            }
            try
            {
                user.ModifiedBy = session.UserId;
                user.ModifiedOn = DateTime.Now;
                user.UserFullname = entity.UserFullname;
                user.UserName = entity.UserName;
                user.UserEmail = entity.UserEmail;
                user.EmpId = entity.EmpId;
                user.Mobile = entity.Mobile;


                _mainRepositoryManager.SysUserRepository.Update(user);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);



                return await Result<string>.SuccessAsync("success");
            }
            catch (Exception exp)
            {
                return await Result<string>.FailAsync($"EXP in Update at ( {this.GetType()} ) , Message: {exp.Message} --- {(exp.InnerException != null ? "InnerExp: " + exp.InnerException.Message : "no inner")}");
            }
        }

        // دالة لجلب مسار الصورة
        public async Task<string?> GetUserPhotoPathAsync(long userId)
        {
            var user = await _mainRepositoryManager.SysUserRepository.GetById(userId);
            return user?.UserPhoto;
        }

        // دالة لإزالة مسار الصورة
        public async Task<bool> RemoveUserPhotoPathAsync(long userId)
        {
            var user = await _mainRepositoryManager.SysUserRepository.GetById(userId);
            if (user == null)
                return false;

            user.UserPhoto = null; // إزالة مسار الصورة
            _mainRepositoryManager.SysUserRepository.Update(user); // حفظ التغييرات في قاعدة البيانات
            return true;
        }

        public async Task<string?> GetUserPhotoPath(long userId)
        {
            // استخدم Repository لجلب بيانات المستخدم
            var user = await _mainRepositoryManager.SysUserRepository.GetById(userId);
            return user?.UserPhoto; // ارجع المسار المحفوظ للصورة
        }
    }
}
