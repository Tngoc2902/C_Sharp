namespace WebApplication1.Application.Interfaces
{
    public interface IAggregateRoot : IDisposable
    {
        Task SaveAsync(CancellationToken cancellationToken = default);
    }
}
