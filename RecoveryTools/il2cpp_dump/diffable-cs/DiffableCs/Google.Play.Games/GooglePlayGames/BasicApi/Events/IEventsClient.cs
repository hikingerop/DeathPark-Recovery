namespace GooglePlayGames.BasicApi.Events;

[Token(Token = "0x20000A0")]
public interface IEventsClient
{

	[Token(Token = "0x6000320")]
	public void FetchAllEvents(DataSource source, Action<ResponseStatus, List`1<IEvent>> callback) { }

	[Token(Token = "0x6000321")]
	public void FetchEvent(DataSource source, string eventId, Action<ResponseStatus, IEvent> callback) { }

	[Token(Token = "0x6000322")]
	public void IncrementEvent(string eventId, uint stepsToIncrement) { }

}

