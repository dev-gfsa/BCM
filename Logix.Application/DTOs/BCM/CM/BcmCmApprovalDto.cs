using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logix.Application.DTOs.BCM.CM
{
    public class BcmCmApprovalDto
    {
      
        public long Id { get; set; }

      
        public long RequestId { get; set; }

       

        public long EmployeeId { get; set; }

     
        public string EventDate { get; set; } = null!;


        public bool IsDeleted { get; set; }
        public string? Nots { get; set; }
    }

    public class BcmCmApprovalAddDto
    {
        public long RequestId { get; set; }

       

        public long EmployeeId { get; set; }

     
        public string EventDate { get; set; } = null!;


        public long? RequestStatusId { get; set; }
        public string? Nots { get; set; }
    }

    public class BcmCmApprovalEditDto
    {
        public long Id { get; set; }
        public long RequestId { get; set; }

       

        public long EmployeeId { get; set; }

        public long? RequestStatusId { get; set; }

        public string EventDate { get; set; } = null!;

      
        public string? Nots { get; set; }
    }

    public class BcmCmApprovalFilterDto
    {
        public long? RequestId { get; set; } = 0;

        public long? RequestStatusId { get; set; } = 0;

        public long? EmployeeId { get; set; }= 0;



        public string? EventDate { get; set; } = "";


        public string? Nots { get; set; } = "";
    }
}
