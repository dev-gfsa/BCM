namespace Logix.API.Services.JsonService
{
    public interface IJsonService
    {
        //byte[] Write<T>(IList<T> registers);
        Task<byte[]> Write<T>(IList<T> registers);
    }
}
