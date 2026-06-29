namespace Logix.API.Services.XmlService
{
    public interface IXmlService
    {
        //byte[] Write<T>(IList<T> registers);
        Task<byte[]> Write<T>(IList<T> registers);
    }
}
