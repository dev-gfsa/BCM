using System.Globalization;
using Logix.Application.Validators;

namespace Logix.Application.DTOs.Main
{
    public class SysExchangeRateFilterDto
    {
        public long? CurrencyFromID { get; set; }
        public long? CurrencyToID { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
    }

    public class SysExchangeRateDto
    {
        public long Id { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("FFrom", "Main")]
        public long CurrencyFromID { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("TTo", "Main")]
        public long CurrencyToID { get; set; }

        [CustomRequired]
        [CustomDisplay("Tdate", "Common")]
        public string ExchangeDate { get; set; } = DateTime.Now.ToString("yyyy/MM/dd", CultureInfo.InvariantCulture); //DateTime.ParseExact(DateTime.Now.ToString(), "yyyy/MM/dd", new CultureInfo("en-US")).ToString();

        [CustomRequired]
        [CustomDisplay("Value", "Main")]
        public decimal? ExchangeRate { get; set; }

        //public long? CreatedBy { get; set; }
        //public DateTime? CreatedOn { get; set; }
        //public long? ModifiedBy { get; set; }
        //public DateTime? ModifiedOn { get; set; }
        public bool? IsDeleted { get; set; }

        // for filter
        public string? FromDate { get; set; }
        public string? ToDate { get; set; }
    }

    public class SysExchangeRateEditDto
    {
        public long Id { get; set; }
        [RequiredDDL(0)]
        [CustomDisplay("FFrom", "Main")]
        public long CurrencyFromID { get; set; }

        [RequiredDDL(0)]
        [CustomDisplay("TTo", "Main")]
        public long CurrencyToID { get; set; }

        [CustomRequired]
        [CustomDisplay("Tdate", "Common")]
        public string ExchangeDate { get; set; }

        [CustomRequired]
        [CustomDisplay("Value", "Main")]
        public decimal ExchangeRate { get; set; }
    }
}