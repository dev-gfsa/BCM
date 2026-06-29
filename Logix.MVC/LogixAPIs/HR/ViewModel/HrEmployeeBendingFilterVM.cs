using Logix.Application.DTOs.HR;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.MVC.LogixAPIs.HR.ViewModel
{
    public class HrEmployeeBendingFilterVM
    {
        public long Id { get; set; }
        //رقم الموظف
        public string EmpId { get; set; }
        //اسم الموظف عربي
        public string? EmpName { get; set; }
        public int? BranchId { get; set; }
        public int? JobTypeId { get; set; }
        public int? FacilityId { get; set; }
        public int? NationalityId { get; set; }
        public int? JobNameId { get; set; }
        public int? DeptId { get; set; }
        public string? BorderID { get; set; }
        public int? LocationProjectId { get; set; }
        public int? SponsorsID { get; set; }
        public string? PassportID { get; set; }

    }
}
