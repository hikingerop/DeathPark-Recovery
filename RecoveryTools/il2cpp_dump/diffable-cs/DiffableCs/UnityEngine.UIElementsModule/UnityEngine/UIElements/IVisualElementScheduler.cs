namespace UnityEngine.UIElements;

[Token(Token = "0x20004F5")]
public interface IVisualElementScheduler
{

	[Token(Token = "0x60023C1")]
	public IVisualElementScheduledItem Execute(Action<TimerState> timerUpdateEvent) { }

	[Token(Token = "0x60023C2")]
	public IVisualElementScheduledItem Execute(Action updateEvent) { }

}

