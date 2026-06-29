using Logix.Application.Validators;

namespace Logix.MVC.LogixAPIs.HR.ViewModel
{
    public class HrAttLocationFilterVM
    {
        [CustomDisplay("name", "Common")]
        public string? LocationName { get; set; }
    }
}
