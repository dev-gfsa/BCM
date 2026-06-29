using System.ComponentModel.DataAnnotations;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.Main
{

    public class SysVatGroupFilterDto
    {

        [CustomDisplay("VATName", "Acc")]
        public string? VatName { get; set; }

        [CustomDisplay("VATRate", "Acc")]
        public decimal? VatRate { get; set; }

    }
    public class SysVatGroupDto
    {

        public long VatId { get; set; }

        [StringLength(50)]
        [CustomRequired]
        [CustomDisplay("VATName", "Acc")]
        public string? VatName { get; set; }
        [CustomRequired]
        [CustomDisplay("VATRate", "Acc")]
        public decimal? VatRate { get; set; }
        //[CustomRequired]
        [CustomDisplay("VATSalesAcc", "Acc")]
        public long? SalesVatAccountId { get; set; }
        //[CustomRequired]
        [CustomDisplay("VATPurshaseAcc", "Acc")]
        public long? PurchasesVatAccountId { get; set; }

        public long? FacilityId { get; set; }
        public long? CreatedBy { get; set; }

        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }
        [CustomDisplay("VATSalesAcc", "Acc")]
        public string? SalesVatAccountCode { get; set; }
        [CustomDisplay("VATPurshaseAcc", "Acc")]
        public string? PurchasesVatAccountCode { get; set; }
    }
    public class SysVatGroupEditDto
    {

        public long VatId { get; set; }

        [StringLength(50)]
        [CustomRequired]
        [CustomDisplay("VATName", "Acc")]
        public string? VatName { get; set; }
        [CustomRequired]
        [CustomDisplay("VATRate", "Acc")]
        public decimal? VatRate { get; set; }
        //[CustomRequired]
        [CustomDisplay("VATSalesAcc", "Acc")]
        public long? SalesVatAccountId { get; set; }
        //[CustomRequired]
        [CustomDisplay("VATPurshaseAcc", "Acc")]
        public long? PurchasesVatAccountId { get; set; }


        public long? ModifiedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        [CustomDisplay("VATSalesAcc", "Acc")]
        public string? SalesVatAccountCode { get; set; }
        [CustomDisplay("VATPurshaseAcc", "Acc")]
        public string? PurchasesVatAccountCode { get; set; }
    }


}
