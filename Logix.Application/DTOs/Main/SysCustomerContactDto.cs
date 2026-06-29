using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.Main
{
    public class SysCustomerContactDto
    {
        public long Id { get; set; }
        public int? CusId { get; set; }

        [StringLength(50)]
        [CustomDisplay("IDNo", "PM")]
        //[CustomRequired]
        public string? IdNo { get; set; }
        [StringLength(1500)]
        [CustomDisplay("name", "Common")]
        [CustomRequired]
        public string? Name { get; set; }

        [StringLength(1500)]
        [CustomDisplay("JobName", "PM")]
        [CustomRequired]
        public string? JobName { get; set; }

        [StringLength(2500)]
        [CustomDisplay("WorkPlace", "PM")]
        public string? JobAddress { get; set; }
        [StringLength(50)]
        [CustomDisplay("mobile", "Common")]
        [CustomRequired]
        public string? Mobile { get; set; }
        [StringLength(50)]
        [CustomDisplay("phone", "Common")]
        public string? Phone { get; set; }
        public bool? IsDeleted { get; set; }
        [StringLength(50)]
        [RegularExpression(@"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$",
        ErrorMessage = "Invalid email address")]
        public string? Email2 { get; set; }
        [StringLength(50)]
        [CustomDisplay("email", "Common")]
        [RegularExpression(@"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$",
        ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }
        [StringLength(50)]
        public string? AcademicDegree { get; set; }
        public string? Experiences { get; set; }
    }
}
