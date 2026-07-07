namespace ConcurrentTicketBooker.Core;

public interface IExternalApi
{
    public Task<bool> ExternalCall();
}
