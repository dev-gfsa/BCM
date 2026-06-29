using Logix.Application.DTOs.HR;
using Logix.Domain.HR;

namespace Logix.MVC.LogixAPIs.HR.ViewModel
{
    public class EmpKpiVM
    {
        public HrKpiDto? hrKpidto { get; set; }
        public decimal? Degree_Total { get; set; }
    }
}
