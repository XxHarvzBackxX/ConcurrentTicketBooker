namespace ConcurrentTicketBooker.Core;

public sealed record BookingResult
{
	public enum Status { Unresolved, Confirmed, SoldOut, NotEnoughTickets, InvalidRequest }
	public string UserId { get; set; } = "";
	public int TicketsRequested { get; set; }
	public int TicketsBooked { get; set; }
	public Status BookingStatus { get; set; } = Status.Unresolved;

	public string GetResultMessage() =>
		BookingStatus switch
		{
			Status.Unresolved => "Booking in progress",
			Status.Confirmed => "Booking confirmed",
			Status.SoldOut => "Sold out",
			Status.NotEnoughTickets => "Not enough tickets remaining",
			_ => "Invalid booking request",
		};

	public bool IsSuccessful() => BookingStatus is Status.Confirmed;
	private void Validate()
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(UserId);

		if (!Enum.IsDefined(BookingStatus))
			throw new ArgumentException("Invalid booking status.");

		if (TicketsRequested <= 0)
			throw new ArgumentException("Tickets requested must be greater than zero.");

		if (TicketsBooked < 0)
			throw new ArgumentException("Tickets booked cannot be negative.");
	}

	public BookingResult(BookingRequest request, Status status)
	{
		UserId = request.UserId;
		TicketsRequested = request.TicketQuantity;
		TicketsBooked = status == Status.Confirmed ? request.TicketQuantity : 0;
		BookingStatus = status;

		Validate();
	}

	public BookingResult(string userId, int ticketsRequested, int ticketsBooked, Status status)
	{
		UserId = userId;
		TicketsRequested = ticketsRequested;
		TicketsBooked = ticketsBooked;
		BookingStatus = status;

		Validate();
	}
}
