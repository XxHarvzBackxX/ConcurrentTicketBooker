using ConcurrentTicketBooker.Core;
using BookingStatus = ConcurrentTicketBooker.Core.BookingResult.Status;

namespace ConcurrentTicketBooker.Tests;

[TestFixture]
public class SafeTickerBookerTests
{
    public ITicketBooker _ticketBooker = null!;

    [SetUp]
    public void Setup()
    {
        _ticketBooker = null!;
    }

    [Test]
    public async Task Given_10Tickets_When_100UsersBookConcurrently_Then_SafeBookerDoesNotOversell()
    {
        // Arrange
        TicketInventory ticketInventory = new TicketInventory(10);
        IExternalApi externalApi = new DelayingExternalApi();
        _ticketBooker = new SafeTicketBooker(ticketInventory, externalApi);

        List<BookingRequest> requests = Enumerable.Range(1, 100)
            .Select(i => new BookingRequest($"user-{i}", 1))
            .ToList();

        // Act
        BookingResult[] results = await Task.WhenAll(
            requests.Select(request => _ticketBooker.ProcessBookingRequest(request)));

        int successfulBookings = results.Count(result => result.BookingStatus == BookingStatus.Confirmed);
        int failedBookings = results.Length - successfulBookings;

        // Assert
        Assert.Multiple(() =>
        {
            Assert.That(successfulBookings, Is.EqualTo(10));
            Assert.That(failedBookings, Is.EqualTo(90));

            Assert.That(ticketInventory.TicketsSold, Is.EqualTo(10));
            Assert.That(ticketInventory.RemainingTickets, Is.EqualTo(0));

            Assert.That(ticketInventory.TicketsSold, Is.LessThanOrEqualTo(ticketInventory.StartingTicketCount));
            Assert.That(ticketInventory.RemainingTickets, Is.GreaterThanOrEqualTo(0));
        });
    }
}
