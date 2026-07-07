using ConcurrentTicketBooker.Core;
using BookingStatus = ConcurrentTicketBooker.Core.BookingResult.Status;

namespace ConcurrentTicketBooker.Tests;

[TestFixture]
public class UnsafeTicketBookerTests
{
    public ITicketBooker _ticketBooker = null!;

    [SetUp]
    public void Setup()
    {
        _ticketBooker = null!;
    }

    [TestCase(10, 1, 9, 1, BookingStatus.Confirmed)]
    [TestCase(0, 1, 0, 0, BookingStatus.SoldOut)]
    [TestCase(2, 3, 2, 0, BookingStatus.NotEnoughTickets)]
    public async Task Given_TotalTickets_When_1UserBooksAnAmountOfTickets_Then_BookingGivesExpectedResult(
        int startingTickets,
        int purchasedTickets,
        int expectedRemainingTickets,
        int expectedTicketsSold,
        BookingStatus expectedBookingStatus)
    {
        // Arrange
        TicketInventory ticketInventory = new TicketInventory(startingTickets);
        IExternalApi externalApi = new DelayingExternalApi();
        _ticketBooker = new UnsafeTicketBooker(ticketInventory, externalApi);

        string userId = TestConstants.GetNewUserId();
        BookingRequest bookingRequest = new BookingRequest(userId, purchasedTickets);

        // Act
        BookingResult result = await _ticketBooker.ProcessBookingRequest(bookingRequest);

        // Assert
        Assert.That(result.BookingStatus, Is.EqualTo(expectedBookingStatus));
        Assert.That(result.TicketsRequested, Is.EqualTo(purchasedTickets));
        Assert.That(result.TicketsBooked, Is.EqualTo(expectedTicketsSold));

        Assert.That(ticketInventory.TicketsSold, Is.EqualTo(expectedTicketsSold));
        Assert.That(ticketInventory.RemainingTickets, Is.EqualTo(expectedRemainingTickets));
    }

    [TestCase(null, 3)]
    [TestCase("", 3)]
    [TestCase(" ", 3)]
    [TestCase("valid-user", 0)]
    [TestCase("valid-user", -3)]
    public void Given_InvalidBookingRequest_When_Created_Then_ThrowsArgumentException(
        string? userId,
        int purchasedTickets)
    {
        // Arrange, Act & Assert
        Assert.That(
            () => new BookingRequest(userId!, purchasedTickets),
            Throws.InstanceOf<ArgumentException>());
    }

    [Test]
    public async Task Given_10Tickets_When_100UsersBookConcurrently_Then_UnsafeBookerCanOversell()
    {
        // Arrange
        TicketInventory ticketInventory = new TicketInventory(10);
        IExternalApi externalApi = new DelayingExternalApi();
        _ticketBooker = new UnsafeTicketBooker(ticketInventory, externalApi);

        List<BookingRequest> requests = Enumerable.Range(1, 100)
            .Select(i => new BookingRequest($"user-{i}", 1))
            .ToList();

        // Act
        BookingResult[] results = await Task.WhenAll(
            requests.Select(request => _ticketBooker.ProcessBookingRequest(request)));

        int successfulBookings = results.Count(result => result.BookingStatus == BookingStatus.Confirmed);

        // Assert
        Assert.That(successfulBookings, Is.GreaterThan(10));
        Assert.That(ticketInventory.TicketsSold, Is.GreaterThan(10));
        Assert.That(ticketInventory.RemainingTickets, Is.LessThan(0));
    }
}
