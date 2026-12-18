namespace UnityEngine.UIElements;

[Token(Token = "0x20001F3")]
internal interface IMouseEventInternal
{

	[Token(Token = "0x17000284")]
	public IPointerEvent sourcePointerEvent
	{
		[Token(Token = "0x6000E0F")]
		 get { } //Length: 0
		[Token(Token = "0x6000E10")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000283")]
	public bool triggeredByOS
	{
		[Token(Token = "0x6000E0D")]
		 get { } //Length: 0
		[Token(Token = "0x6000E0E")]
		 set { } //Length: 0
	}

	[Token(Token = "0x6000E0F")]
	public IPointerEvent get_sourcePointerEvent() { }

	[Token(Token = "0x6000E0D")]
	public bool get_triggeredByOS() { }

	[Token(Token = "0x6000E10")]
	public void set_sourcePointerEvent(IPointerEvent value) { }

	[Token(Token = "0x6000E0E")]
	public void set_triggeredByOS(bool value) { }

}

