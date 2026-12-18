namespace UnityEngine.UIElements;

[Token(Token = "0x20001E9")]
public interface IKeyboardEvent
{

	[Token(Token = "0x1700026E")]
	public char character
	{
		[Token(Token = "0x6000DD5")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700026F")]
	public KeyCode keyCode
	{
		[Token(Token = "0x6000DD6")]
		 get { } //Length: 0
	}

	[Token(Token = "0x1700026D")]
	public EventModifiers modifiers
	{
		[Token(Token = "0x6000DD4")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000DD5")]
	public char get_character() { }

	[Token(Token = "0x6000DD6")]
	public KeyCode get_keyCode() { }

	[Token(Token = "0x6000DD4")]
	public EventModifiers get_modifiers() { }

}

