namespace UnityEngine.UIElements;

[Token(Token = "0x20004F4")]
public interface IVisualElementScheduledItem
{

	[Token(Token = "0x17000963")]
	public bool isActive
	{
		[Token(Token = "0x60023BA")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60023BF")]
	public IVisualElementScheduledItem Every(long intervalMs) { }

	[Token(Token = "0x60023BD")]
	public void ExecuteLater(long delayMs) { }

	[Token(Token = "0x60023BA")]
	public bool get_isActive() { }

	[Token(Token = "0x60023BC")]
	public void Pause() { }

	[Token(Token = "0x60023BB")]
	public void Resume() { }

	[Token(Token = "0x60023BE")]
	public IVisualElementScheduledItem StartingIn(long delayMs) { }

	[Token(Token = "0x60023C0")]
	public IVisualElementScheduledItem Until(Func<Boolean> stopCondition) { }

}

