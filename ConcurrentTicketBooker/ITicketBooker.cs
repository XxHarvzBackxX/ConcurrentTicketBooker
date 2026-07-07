namespace ConcurrentTicketBooker.Core;

public interface ITicketBooker
{
	public Task<BookingResult> ProcessBookingRequest(BookingRequest request);
}
