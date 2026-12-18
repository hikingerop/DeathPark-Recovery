namespace System.Text;

[Token(Token = "0x200027C")]
public sealed class EncoderExceptionFallbackBuffer : EncoderFallbackBuffer
{

	[Token(Token = "0x17000216")]
	public virtual int Remaining
	{
		[Address(RVA = "0x131A570", Offset = "0x131A570", Length = "0x8")]
		[Token(Token = "0x6001518")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x131A068", Offset = "0x131A068", Length = "0x8")]
	[Token(Token = "0x6001513")]
	public EncoderExceptionFallbackBuffer() { }

	[Address(RVA = "0x131A0DC", Offset = "0x131A0DC", Length = "0xA4")]
	[Token(Token = "0x6001514")]
	public virtual bool Fallback(char charUnknown, int index) { }

	[Address(RVA = "0x131A1B0", Offset = "0x131A1B0", Length = "0x214")]
	[Token(Token = "0x6001515")]
	public virtual bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	[Address(RVA = "0x131A570", Offset = "0x131A570", Length = "0x8")]
	[Token(Token = "0x6001518")]
	public virtual int get_Remaining() { }

	[Address(RVA = "0x131A560", Offset = "0x131A560", Length = "0x8")]
	[Token(Token = "0x6001516")]
	public virtual char GetNextChar() { }

	[Address(RVA = "0x131A568", Offset = "0x131A568", Length = "0x8")]
	[Token(Token = "0x6001517")]
	public virtual bool MovePrevious() { }

}

