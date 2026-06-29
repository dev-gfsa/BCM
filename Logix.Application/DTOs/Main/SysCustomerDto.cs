using System.ComponentModel.DataAnnotations;
using Logix.Application.DTOs.Main;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.Main
{
    public class SysCustomerDto
    {

        public long? Id { get; set; }
        public int? CusTypeId { get; set; }
        [CustomDisplay("No", "Common")]
        public string? Code { get; set; }
        [CustomRequired]
        [CustomDisplay("ar_name", "Common")]
        public string? Name { get; set; }
        [CustomRequired]
        [CustomDisplay("en_name", "Common")]
        public string? Name2 { get; set; }
        [CustomRequired]
        [CustomDisplay("IDNo", "PM")]
        public string? IdNo { get; set; }
        [CustomDisplay("IDDate", "PM")]
        public string? IdDate { get; set; }
        [RequiredDDL(-1)]
        [CustomDisplay("IDType", "PM")]
        public int? IdType { get; set; }
        [CustomDisplay("IssuingAuthority", "PM")]
        public string? IdIssuer { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("Nationality", "PM")]
        public int? NationalityId { get; set; }
        [CustomDisplay("name", "Common")]
        public string? CustomerName { get; set; }
        [CustomDisplay("email", "Common")]
        [RegularExpression(@"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$",
        ErrorMessage = "Invalid email address")]
        public string? Email { get; set; }

        [RegularExpression(@"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$",
        ErrorMessage = "Invalid email address")]
        public string? Email2 { get; set; }
        [CustomDisplay("phone", "Common")]
        public string? Phone { get; set; }
        [CustomDisplay("fax", "Common")]
        public string? Fax { get; set; }
        [CustomDisplay("mobile", "Common")]
        //[CustomRequired]
        public string? Mobile { get; set; }
        [CustomDisplay("address", "Common")]
        public string? Address { get; set; }
        [CustomDisplay("notes", "Common")]
        public string? Note { get; set; }
        public string? RepresentedBy { get; set; }
        [CustomDisplay("JobName", "PM")]
        public string? JobName { get; set; }
        [CustomDisplay("WorkPlace", "PM")]
        public string? JobAddress { get; set; }

        public string? Photo { get; set; }
        [CustomDisplay("IDNo", "PM")]
        public string? SponsorId { get; set; }
        [CustomDisplay("name", "Common")]
        public string? SponsorName { get; set; }
        [CustomDisplay("JobName", "PM")]
        public string? SponsorJobName { get; set; }
        [CustomDisplay("WorkPlace", "PM")]
        public string? SponsorJobAddress { get; set; }
        [CustomDisplay("mobile", "Common")]
        public string? SponsorMobile { get; set; }
        [CustomDisplay("phone", "Common")]
        public string? SponsorPhone { get; set; }
        [CustomDisplay("email", "Common")]
        [RegularExpression(@"^[a-zA-Z0-9.!#$%&'*+/=?^_`{|}~-]+@[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?(?:\.[a-zA-Z0-9](?:[a-zA-Z0-9-]{0,61}[a-zA-Z0-9])?)*$",
        ErrorMessage = "Invalid email address")]
        public string? SponsorEmail { get; set; }
        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("branch", "Common")]
        public int? BranchId { get; set; }
        [CustomDisplay("Region", "PM")]
        public int? CityId { get; set; }
        [CustomDisplay("Bank", "PM")]
        public int? BankId { get; set; }
        [CustomDisplay("BankAccountNo", "PM")]
        public string? BankAccount { get; set; }

        public long? AccAccountId { get; set; }

        // =========== this for input only ==================
        public string? AccAccountCode { get; set; }
        public string? AccAccountName { get; set; }

        public bool AccSeparate { get; set; }

        public long? FacilityId { get; set; }
        [CustomDisplay("CreditLimit", "PM")]
        [CustomRequired]
        public decimal CreditLimit { get; set; }
        [CustomDisplay("CustomerCategory", "PM")]
        [RequiredDDL(0)]
        public int? GroupId { get; set; }
        [CustomDisplay("CustomerType", "PM")]
        public int? ComanyType { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("Currency", "PM")]
        public int? CurrencyId { get; set; }
        [CustomDisplay("Salesperson", "PM")]
        public long? EmpId { get; set; }
        [CustomDisplay("Salesperson", "PM")]
        public string? EmpCode { get; set; }
        public string? EmpName { get; set; }
        [CustomDisplay("PricesGroup", "PM")]
        public long? ItemPriceMId { get; set; }
        [CustomDisplay("Source", "PM")]
        public int? SourceId { get; set; }

        public int? StatusId { get; set; }

        public string? ShareWithUsers { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("Activity", "PM")]
        public int? IndustryId { get; set; }


        public string? NumberOfEmployees { get; set; }

        public bool VatEnable { get; set; }
        [CustomDisplay("ApplyVat", "PM")]
        public string? VatNumber { get; set; }
        [CustomRequired]
        [CustomDisplay("DebtPeriodDays", "PM")]
        public int DuePeriodDays { get; set; }

        public string? CollectorName { get; set; }
        [CustomDisplay("WorkStartDate", "PM")]

        public string? CreatedDate { get; set; }
        [CustomDisplay("Latitude", "PM")]
        public string? Latitude { get; set; }
        [CustomDisplay("LongitudeGPS", "PM")]
        public string? Longitude { get; set; }
        [CustomRequired]
        [CustomDisplay("SafetyPeriodDays", "PM")]
        public int SafetyPeriodDays { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("CustomerStatus", "PM")]
        public int? Enable { get; set; }
        [CustomDisplay("PaymentType", "PM")]
        public int? PaymentType { get; set; }
        [CustomDisplay("SalesType", "PM")]
        public int? SalesType { get; set; }
        [CustomDisplay("SalesRegion", "PM")]
        public int? SalesArea { get; set; }
        [CustomDisplay("PointOfSale", "PM")]
        public int? PosId { get; set; }
        [CustomDisplay("WeeklyVisitDays", "PM")]
        public string? DaysOfVisit { get; set; }
        public int? Gender { get; set; }

        public string? RefranceCode { get; set; }

        public string? MemberId { get; set; }

        public string? FristName { get; set; }

        public string? SecondName { get; set; }

        public string? ThirdName { get; set; }

        public string? FourthName { get; set; }


        public int? TitleId { get; set; }


        public string? Veneration { get; set; }

        public string? ContactBy { get; set; }

        public string? DateOfBirth { get; set; }

        public long? ParentId { get; set; }

        public int? ParentRelativeType { get; set; }

        public int? StdStatusId { get; set; }

        public int? StdGradeId { get; set; }

        public long? AppId { get; set; }

        public string? UniversityId { get; set; }

        public string? IdExpireDate { get; set; }

        public string? OwnerIdNo { get; set; }

        public bool? FreeMaintenance { get; set; }

        public bool? PreventiveMaintenance { get; set; }

        public bool? CorrectionalMaintenance { get; set; }

        public long? JobId { get; set; }
        public string? Vission { get; set; }
        public string? Mission { get; set; }
        public string? Objective { get; set; }

        public int? IsbusinessPartner { get; set; }
        public string? AcademicDegree { get; set; }
        public int? RateFileCompletion { get; set; }

        public bool? Iscompleted { get; set; }

        public string? AttachmentIbn { get; set; }

        public string? AttachmentProfile { get; set; }

        public string? CountEmployeePrimary { get; set; }

        public string? CountEmployeeForeign { get; set; }

        public string? AttachmentOrganizationalchart { get; set; }
        public string? OtherDetails { get; set; }

        public string? SponsorPobox { get; set; }

        public string? SponsorZipCode { get; set; }

        public string? SponsorAttachment { get; set; }

        public string? Pobox { get; set; }

        public string? ZipCode { get; set; }

        public string? Attachment { get; set; }

        public int? PortalCusTypeId { get; set; }
        public bool? PortalCondition { get; set; }

        public bool? OwnerProperty { get; set; }
        public long? AccountManagerID { get; set; }
        public string? LocationURL { get; set; }

        public bool? RequestUpdate { get; set; }
        public string? CustomerIDNo { get; set; }
        [CustomDisplay("mobile", "Common")]

        public string? CustomerMobile { get; set; }
        public string? NoteUpdate { get; set; }
        [CustomRequired]
        [CustomDisplay("StreetName", "Main")]
        public string? StreetName { get; set; }

        [CustomDisplay("BuildingNumber", "Main")]
        public string? BuildingNumber { get; set; }
        [CustomRequired]
        [CustomDisplay("DistrictName", "Main")]
        public string? DistrictName { get; set; }
        [CustomRequired]
        [CustomDisplay("RegionName", "Main")]
        public string? RegionName { get; set; }
        public bool CodeReadOnly { get; set; }
    }
}
public class SysCustomerEditDto : SysCustomerDto
{
    public SysCustomerEditDto()
    {
        AttDays = new List<HrAttDayVM>();
    }
    public List<HrAttDayVM> AttDays { get; set; }
}