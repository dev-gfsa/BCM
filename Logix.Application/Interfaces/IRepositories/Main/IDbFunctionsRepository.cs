namespace Logix.Application.Interfaces.IRepositories.Main
{
    public interface IDbFunctionsRepository
    {
        Task<int> DateDiff_day2(string SDate, string EDate);

    }

}
