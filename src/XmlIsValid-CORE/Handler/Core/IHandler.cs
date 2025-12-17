namespace XmlIsValid_CORE.Handler.Core
{
    public interface IHandler<TRequest, TResponse>
    {
        Task<TResponse> ExecuteAsync(TRequest request);
    }
}
