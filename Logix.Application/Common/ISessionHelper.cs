using Logix.Application.Extensions;
using Microsoft.AspNetCore.Http;

namespace Logix.Application.Common
{
    public interface ISessionHelper
    {
        bool ClearSession();
        T GetData<T>(string key);
        void AddData<T>(string key, T value);
        void SetMainData(long userId, int empId, int groupId, long facilityId, long finYear, int language, string branches);

        long UserId { get; }
        int EmpId { get; }
        long FacilityId { get; }
        long DeptId { get; }
        int GroupId { get; }
        int Language { get; }
        long PeriodId { get; }
        string Branches { get; }
        string OldBaseUrl { get; }
        string CoreBaseUrl { get; }
    }

    public class SessionHelper : ISessionHelper
    {
        private readonly ISession _session;

        public long UserId => _session.GetData<long>("UserId");
        public int EmpId => _session.GetData<int>("EmpId");
        public long FacilityId => _session.GetData<long>("FacilityId");
        public long DeptId => _session.GetData<long>("DeptId");
        public int GroupId => _session.GetData<int>("GroupId");
        public int Language => _session.GetData<int>("Language");
        public string OldBaseUrl => _session.GetData<string>("OldBaseUrl");
        public string CoreBaseUrl => _session.GetData<string>("CoreBaseUrl");
        public long PeriodId => _session.GetData<long>("Period");
        public string Branches => _session.GetData<string>("Branches");
        public SessionHelper(IHttpContextAccessor httpContextAccessor)
        {
            if (httpContextAccessor != null)
            {
                if (httpContextAccessor.HttpContext != null)
                {
                    _session = httpContextAccessor.HttpContext.Session;
                }
            }
        }

        public T GetData<T>(string key)
        {
            return _session.GetData<T>(key);
        }

        public void AddData<T>(string key, T value)
        {
            _session.AddData<T>(key, value);
        }

        public void SetMainData(long userId, int empId, int groupId, long facilityId, long DeptId, int language, string branches)
        {
            _session.AddData<long>("UserId", userId);
            _session.AddData<int>("EmpId", empId);
            _session.AddData<int>("GroupId", groupId);
            _session.AddData<long>("FacilityId", facilityId);
            _session.AddData<long>("DeptId", DeptId);
            _session.AddData<int>("Language", language);
            _session.AddData<string>("Branches", branches);
        }

        public bool ClearSession()
        {
            try
            {
                _session.Clear();
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
