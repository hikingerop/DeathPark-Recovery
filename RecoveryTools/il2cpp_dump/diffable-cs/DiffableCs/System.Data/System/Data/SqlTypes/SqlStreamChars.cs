namespace System.Data.SqlTypes;

[Token(Token = "0x20000BB")]
internal abstract class SqlStreamChars
{

	[Token(Token = "0x1700016F")]
	public abstract long Length
	{
		[Token(Token = "0x6000A4A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000170")]
	public abstract long Position
	{
		[Token(Token = "0x6000A4B")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6000A4A")]
	public abstract long get_Length() { }

	[Token(Token = "0x6000A4B")]
	public abstract long get_Position() { }

	[Token(Token = "0x6000A4C")]
	public abstract int Read(Char[] buffer, int offset, int count) { }

	[Token(Token = "0x6000A4D")]
	public abstract long Seek(long offset, SeekOrigin origin) { }

}

