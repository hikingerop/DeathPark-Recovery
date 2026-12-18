namespace UnityEngine.UIElements;

[Token(Token = "0x2000224")]
internal interface IPointerEventInternal
{

	[Token(Token = "0x170002BD")]
	public IMouseEvent compatibilityMouseEvent
	{
		[Token(Token = "0x6000F12")]
		 get { } //Length: 0
		[Token(Token = "0x6000F13")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170002BE")]
	public int displayIndex
	{
		[Token(Token = "0x6000F14")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170002BC")]
	public bool triggeredByOS
	{
		[Token(Token = "0x6000F10")]
		 get { } //Length: 0
		[Token(Token = "0x6000F11")]
		 set { } //Length: 0
	}

	[Token(Token = "0x6000F12")]
	public IMouseEvent get_compatibilityMouseEvent() { }

	[Token(Token = "0x6000F10")]
	public bool get_triggeredByOS() { }

	[Token(Token = "0x6000F13")]
	public void set_compatibilityMouseEvent(IMouseEvent value) { }

	[Token(Token = "0x6000F14")]
	public void set_displayIndex(int value) { }

	[Token(Token = "0x6000F11")]
	public void set_triggeredByOS(bool value) { }

}

