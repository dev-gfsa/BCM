namespace Logix.MVC.LogixAPIs.HR.ViewModel
{
    public class EmpAutoDataVM
    {
        public decimal? Salary { get; set; }
        public decimal? NetSalary { get; set; }
        public DateTime DueDate { get; set; }= DateTime.Now;    
        public string? EmpName { get; set; }
        public decimal? SalryAllownce { get; set; }
        public decimal? SalryDeduction { get; set; }
        public decimal? DeductionRate { get; set; }
        public decimal? DeductionAmount { get; set; }
        public string? NumberofRepetitionDays { get; set; }    
        public int ActionTypeId { get; set; }
    }
}
