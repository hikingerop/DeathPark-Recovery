namespace UnityEngine.UIElements;

[Token(Token = "0x20003E4")]
public interface IStyleValue
{

	[Token(Token = "0x17000848")]
	public StyleKeyword keyword
	{
		[Token(Token = "0x6001E01")]
		 get { } //Length: 0
		[Token(Token = "0x6001E02")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000847")]
	public T value
	{
		[Token(Token = "0x6001DFF")]
		 get { } //Length: 0
		[Token(Token = "0x6001E00")]
		 set { } //Length: 0
	}

	[Token(Token = "0x6001E01")]
	public StyleKeyword get_keyword() { }

	[Token(Token = "0x6001DFF")]
	public T get_value() { }

	[Token(Token = "0x6001E02")]
	public void set_keyword(StyleKeyword value) { }

	[Token(Token = "0x6001E00")]
	public void set_value(T value) { }

}

