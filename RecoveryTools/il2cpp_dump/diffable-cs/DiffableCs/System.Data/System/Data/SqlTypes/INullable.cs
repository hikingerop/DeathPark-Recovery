namespace System.Data.SqlTypes;

[Token(Token = "0x20000A5")]
public interface INullable
{

	[Token(Token = "0x17000142")]
	public bool IsNull
	{
		[Token(Token = "0x6000876")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000876")]
	public bool get_IsNull() { }

}

