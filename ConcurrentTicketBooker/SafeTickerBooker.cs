using BookingStatus = ConcurrentTicketBooker.Core.BookingResult.Status;

namespace ConcurrentTicketBooker.Core;

public sealed class SafeTicketBooker : ITicketBooker
{
    private readonly TicketInventory _ticketInventory;
    private readonly IExternalApi _externalApi;
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public SafeTicketBooker(TicketInventory ticketInventory, IExternalApi externalApi)
    {
        _ticketInventory = ticketInventory;
        _externalApi = externalApi;
    }

    public async Task<BookingResult> ProcessBookingRequest(BookingRequest request)
    {
        await _semaphore.WaitAsync();

        try
        {
            if (_ticketInventory.IsSoldOut)
                return new BookingResult(request, BookingStatus.SoldOut);

            if (!_ticketInventory.CanBookTickets(request.TicketQuantity))
                return new BookingResult(request, BookingStatus.NotEnoughTickets);

            bool externalSuccess = await _externalApi.ExternalCall();

            if (!externalSuccess)
                return new BookingResult(request, BookingStatus.InvalidRequest);

            _ticketInventory.BookTickets(request.TicketQuantity);

            return new BookingResult(request, BookingStatus.Confirmed);
        }
        finally
        {
            _semaphore.Release();
        }
    }
}