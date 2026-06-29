using Logix.Application.DTOs.HR;
using System.ComponentModel.DataAnnotations.Schema;

namespace Logix.MVC.LogixAPIs.HR.ViewModel
{
    public class HrEmployeeBendingVM
    {
        public long Id { get; set; }
        //رقم الموظف
        public string EmpId { get; set; }
        // رقم الهوية 
        public string? IdNo { get; set; }

        //اسم الموظف عربي
        public string? EmpName { get; set; }

        //اسم الموظف انجليزي
        public string? EmpName2 { get; set; }

        // الفرع
        public string? BraName { get; set; }
        // الادارة / القسم 
        public string? DepName { get; set; }

        // الموقع / المشروع
        public string? LocationName { get; set; }

        //حالة الموظف 
        public string? StatusName { get; set; }

        // تاريخ العقد 
        public string? ContractDate { get; set; }

        //  تاريخ انتهاء العقد 
        public string? ContractExpiryDate { get; set; }

        // بواسطة 
        public string? ByName { get; set; }

        // التفاصيل 
        public string? ReasonStatus { get; set; }

        // التاريخ

        public string? theDate { get; set; }

    }
}
