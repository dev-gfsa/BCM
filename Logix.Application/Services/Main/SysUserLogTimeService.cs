using AutoMapper;
using Logix.Application.Common;
using Logix.Application.DTOs.Main;
using Logix.Application.Interfaces.IRepositories;
using Logix.Application.Interfaces.IServices.Main;
using Logix.Application.Wrapper;
using Logix.Domain.Main;

namespace Logix.Application.Services.Main
{
    public class SysUserLogTimeService : GenericQueryService<SysUserLogTime, SysUserLogTimeDto, SysUserLogTimeVw>, ISysUserLogTimeService
    {
        private readonly IMainRepositoryManager _mainRepositoryManager;
        private readonly IMapper _mapper;
        private readonly ISessionHelper session;
        public SysUserLogTimeService(IQueryRepository<SysUserLogTime> queryRepository,
            IMapper mapper,
            IMainRepositoryManager mainRepositoryManager, ISessionHelper session) : base(queryRepository, mapper)
        {
            this._mapper = mapper;
            this._mainRepositoryManager = mainRepositoryManager;
            this.session = session;
        }

        public async Task<IResult<SysUserLogTimeDto>> Add(SysUserLogTimeDto entity, CancellationToken cancellationToken = default)
        {
            await _mainRepositoryManager.UnitOfWork.BeginTransactionAsync(cancellationToken);
            try
            {
                var user = await _mainRepositoryManager.SysUserRepository.GetOne(x => x.UserId == entity.UserId);

                var mapitem = _mapper.Map<SysUserLogTime>(entity);
                var result = await _mainRepositoryManager.SysUserLogTimeRepository.AddAndReturn(mapitem);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                user.LastLogin = DateTime.Now;
                _mainRepositoryManager.SysUserRepository.Update(user);
                await _mainRepositoryManager.UnitOfWork.CompleteAsync(cancellationToken);

                await _mainRepositoryManager.UnitOfWork.CommitTransactionAsync(cancellationToken);

                var map2 = _mapper.Map<SysUserLogTimeDto>(entity);


                return await Result<SysUserLogTimeDto>.SuccessAsync(map2, "succeeded");
            }
            catch (Exception ex)
            {
                return await Result<SysUserLogTimeDto>.FailAsync($"EXP in {GetType()}, Meesage: {ex.Message}");
            }

        }

        public async Task<IResult<IEnumerable<SysUserTypeDto>>> GetAllUserTypes()
        {
            var userTypes = await _mainRepositoryManager.SysUserTypeRepository.GetAll();
            return await Result<IEnumerable<SysUserTypeDto>>.SuccessAsync(_mapper.Map<IEnumerable<SysUserTypeDto>>(userTypes));
        }

        public Task<IResult> Remove(long Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult> Remove(int Id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<IResult<SysUserLogTimeDto>> Update(SysUserLogTimeDto entity, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
