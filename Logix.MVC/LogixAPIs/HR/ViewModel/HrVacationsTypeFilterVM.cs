using Logix.Application.Validators;

namespace Logix.MVC.LogixAPIs.HR.ViewModel
{
    public class HrVacationsTypeFilterVM
    {
        [CustomDisplay("name", "Common")]
        public string? VacationTypeName { get; set; }
    }
}
