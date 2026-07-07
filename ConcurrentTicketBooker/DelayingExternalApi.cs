namespace ConcurrentTicketBooker.Core;

public sealed class DelayingExternalApi : IExternalApi
{
    public Random _random = null!;
    public async Task<bool> ExternalCall()
    {
        await Task.Delay(_random.Next(400, 1500));
        return true;
    }

    public DelayingExternalApi()
    {
        _random = new Random();
    }
}
