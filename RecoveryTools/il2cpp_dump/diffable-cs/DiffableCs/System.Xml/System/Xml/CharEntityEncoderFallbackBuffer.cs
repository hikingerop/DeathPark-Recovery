namespace System.Xml;

[Token(Token = "0x200001D")]
internal class CharEntityEncoderFallbackBuffer : EncoderFallbackBuffer
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000DB")]
	private CharEntityEncoderFallback parent; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000DC")]
	private string charEntity; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000DD")]
	private int charEntityIndex; //Field offset: 0x40

	[Token(Token = "0x17000015")]
	public virtual int Remaining
	{
		[Address(RVA = "0x1540338", Offset = "0x1540338", Length = "0x30")]
		[Token(Token = "0x60000EF")]
		 get { } //Length: 48
	}

	[Address(RVA = "0x153FD8C", Offset = "0x153FD8C", Length = "0x48")]
	[Token(Token = "0x60000EA")]
	internal CharEntityEncoderFallbackBuffer(CharEntityEncoderFallback parent) { }

	[Address(RVA = "0x153FE70", Offset = "0x153FE70", Length = "0x1E4")]
	[Token(Token = "0x60000EB")]
	public virtual bool Fallback(char charUnknown, int index) { }

	[Address(RVA = "0x1540054", Offset = "0x1540054", Length = "0x268")]
	[Token(Token = "0x60000EC")]
	public virtual bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	[Address(RVA = "0x1540338", Offset = "0x1540338", Length = "0x30")]
	[Token(Token = "0x60000EF")]
	public virtual int get_Remaining() { }

	[Address(RVA = "0x15402CC", Offset = "0x15402CC", Length = "0x50")]
	[Token(Token = "0x60000ED")]
	public virtual char GetNextChar() { }

	[Address(RVA = "0x154031C", Offset = "0x154031C", Length = "0x1C")]
	[Token(Token = "0x60000EE")]
	public virtual bool MovePrevious() { }

	[Address(RVA = "0x1540368", Offset = "0x1540368", Length = "0xC")]
	[Token(Token = "0x60000F0")]
	public virtual void Reset() { }

	[Address(RVA = "0x15402BC", Offset = "0x15402BC", Length = "0x10")]
	[Token(Token = "0x60000F1")]
	private int SurrogateCharToUtf32(char highSurrogate, char lowSurrogate) { }

}

