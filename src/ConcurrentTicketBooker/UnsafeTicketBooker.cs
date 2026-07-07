using BookingStatus = ConcurrentTicketBooker.Core.BookingResult.Status;

namespace ConcurrentTicketBooker.Core;

public sealed class UnsafeTicketBooker : ITicketBooker
{
	private TicketInventory _ticketInventory = null!;
	private IExternalApi _externalApi = null!;

	public async Task<BookingResult> ProcessBookingRequest(BookingRequest request)
	{
		if (_ticketInventory.IsSoldOut)
			return new BookingResult(request, BookingStatus.SoldOut);

		if (!_ticketInventory.CanBookTickets(request.TicketQuantity))
			return new BookingResult(request, BookingStatus.NotEnoughTickets);


		bool externalSuccess = await _externalApi.ExternalCall(); // simulated external async call - mock authentication / payments api or something

		if (!externalSuccess)
			return new BookingResult(request, BookingStatus.InvalidRequest);

		_ticketInventory.BookTickets(request.TicketQuantity);

		return new BookingResult(request, BookingStatus.Confirmed);
	}

	public UnsafeTicketBooker(TicketInventory ticketInventory, IExternalApi externalApi)
    {
        _ticketInventory = ticketInventory;
        _externalApi = externalApi;
    }
}
