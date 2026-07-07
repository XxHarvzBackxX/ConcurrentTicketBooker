namespace ConcurrentTicketBooker.Core;

public sealed class TicketInventory
{
	public int StartingTicketCount { get; init; }
	public int TicketsSold { get; set; }
	public int RemainingTickets => StartingTicketCount - TicketsSold;

	public void BookTickets(int quantity)
	{
		//if (!CanBookTickets(quantity)) // for the sake of the race condition demo
		//	return;

		TicketsSold += quantity;
	}

	public bool CanBookTickets(int quantity) => RemainingTickets >= quantity;

	public bool IsSoldOut => RemainingTickets <= 0;

	public TicketInventory(int startingTicketCount)
	{
		StartingTicketCount = startingTicketCount;
	}
}
