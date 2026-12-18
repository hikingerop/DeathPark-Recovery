namespace UnityEngine.UIElements;

[Token(Token = "0x20002BB")]
internal interface IScheduler
{

	[Token(Token = "0x6001311")]
	public void Schedule(ScheduledItem item) { }

	[Token(Token = "0x6001310")]
	public void Unschedule(ScheduledItem item) { }

	[Token(Token = "0x6001312")]
	public void UpdateScheduledEvents() { }

}

