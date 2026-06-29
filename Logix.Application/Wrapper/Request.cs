namespace Logix.Application.Wrapper
{
    public interface IRequest<T>
    {
        T Filter { get; }
        int Take { get; set; }
        int Skip { get; set; }
    }

    public class Request<T> : IRequest<T>
    {
        public T Filter { get; set; }
        public int Take { get; set; } = 10;
        public int Skip { get; set; } = 0;

    }

}
