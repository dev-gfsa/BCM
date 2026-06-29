using Logix.Application.Validators;

namespace Logix.Application.DTOs.Main
{
    public class SysCurrencyDto
    {
        public int Id { get; set; }
        [CustomRequired]
        [CustomDisplay("CurrencyCode", "Main")]
        public string Code { get; set; }
        [CustomRequired]
        [CustomDisplay("CurrencyName", "Main")]
        public string Name { get; set; }
        [CustomRequired]
        [CustomDisplay("CurrencyNameEn", "Main")]
        public string Name2 { get; set; }

        public long? CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public long? ModifiedBy { get; set; }
        public bool? IsDeleted { get; set; }

        [CustomRequired]
        [CustomDisplay("CurrencyNameSubunit", "Main")]
        public string SubunitName { get; set; }

        [CustomRequired]
        [CustomDisplay("CurrencyNameEnSubunit", "Main")]
        public string SubunitName2 { get; set; }

        public int? DecimalPoint { get; set; }

        public string? Symbol { get; set; }
    }

    public class SysCurrencyFilterDto
    {
        public string? Code { get; set; }

        public string? Name { get; set; }
    }

}
public class SysCurrencyEditDto
{
    public int Id { get; set; }

    [CustomRequired]
    [CustomDisplay("CurrencyCode", "Main")]
    public string Code { get; set; }

    [CustomRequired]
    [CustomDisplay("CurrencyName", "Main")]
    public string Name { get; set; }

    [CustomRequired]
    [CustomDisplay("CurrencyNameEn", "Main")]
    public string Name2 { get; set; }

    [CustomRequired]
    [CustomDisplay("CurrencyNameSubunit", "Main")]
    public string SubunitName { get; set; }

    [CustomRequired]
    [CustomDisplay("CurrencyNameEnSubunit", "Main")]
    public string SubunitName2 { get; set; }

    public int? DecimalPoint { get; set; }

    public string? Symbol { get; set; }
}