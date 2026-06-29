namespace Logix.MVC.LogixAPIs.HR.ViewModel
{
    public class HrLicensesFilterVM
    {
        public long? EmpId { get; set; }
        public int? LicenseType { get; set; }
        public string? LicenseNo { get; set; }
        public string? IssuedDate { get; set; }
        public string? ExpiryDate { get; set; }
        public string? EmpName { get; set; }
    }
}
