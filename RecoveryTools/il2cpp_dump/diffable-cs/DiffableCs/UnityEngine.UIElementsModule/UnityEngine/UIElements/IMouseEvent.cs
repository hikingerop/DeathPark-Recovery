namespace UnityEngine.UIElements;

[Token(Token = "0x20001F2")]
public interface IMouseEvent
{

	[Token(Token = "0x17000281")]
	public int button
	{
		[Token(Token = "0x6000E0B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000280")]
	public int clickCount
	{
		[Token(Token = "0x6000E0A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700027E")]
	public Vector2 localMousePosition
	{
		[Token(Token = "0x6000E08")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700027C")]
	public EventModifiers modifiers
	{
		[Token(Token = "0x6000E06")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700027F")]
	public Vector2 mouseDelta
	{
		[Token(Token = "0x6000E09")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700027D")]
	public Vector2 mousePosition
	{
		[Token(Token = "0x6000E07")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000282")]
	public int pressedButtons
	{
		[Token(Token = "0x6000E0C")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000E0B")]
	public int get_button() { }

	[Token(Token = "0x6000E0A")]
	public int get_clickCount() { }

	[Token(Token = "0x6000E08")]
	public Vector2 get_localMousePosition() { }

	[Token(Token = "0x6000E06")]
	public EventModifiers get_modifiers() { }

	[Token(Token = "0x6000E09")]
	public Vector2 get_mouseDelta() { }

	[Token(Token = "0x6000E07")]
	public Vector2 get_mousePosition() { }

	[Token(Token = "0x6000E0C")]
	public int get_pressedButtons() { }

}

