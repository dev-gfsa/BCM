namespace Logix.Application.DTOs.Common
{
    public class BaseRequest
    {
        public int Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        //public int RowCount { get; set; } = 1;

    }
}
