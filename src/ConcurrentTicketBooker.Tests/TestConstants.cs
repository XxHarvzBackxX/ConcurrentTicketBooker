namespace ConcurrentTicketBooker.Tests;

public static class TestConstants
{
    public const string UserIdDefault = "userId-default";
    public static string GetNewUserId()
    {
        return Guid.NewGuid().ToString();
    }
}
