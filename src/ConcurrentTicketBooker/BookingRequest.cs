namespace ConcurrentTicketBooker.Core;
public sealed record BookingRequest
{
	public string UserId { get; set; } = "";
	public int TicketQuantity { get; set; }

	private void Validate()
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(UserId);

		if (TicketQuantity <= 0)
			throw new ArgumentException("Ticket quantity must be greater than zero.");
	}

	public BookingRequest(string userId, int ticketQuantity)
	{
		TicketQuantity = ticketQuantity;
		UserId = userId;

		Validate();
	}
}
