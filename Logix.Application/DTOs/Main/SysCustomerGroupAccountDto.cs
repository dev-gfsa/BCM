using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.Main
{
    public class SysCustomerGroupAccountDto
    {
        public long Id { get; set; }
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "there is no group")]
        public long GroupId { get; set; }
        [RequiredDDL(0, "test1")]
        public int ReferenceTypeId { get; set; }
        [CustomRequired]
        public long? AccountId { get; set; }
        //public long? CreatedBy { get; set; }
        //[Column(TypeName = "datetime")]
        //public DateTime? CreatedOn { get; set; }
        //public long? ModifiedBy { get; set; }
        //[Column(TypeName = "datetime")]
        //public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; } = false;

        //
        public string? AccAccountCode { get; set; }
        public string? AccAccountName { get; set; }
    }
}
