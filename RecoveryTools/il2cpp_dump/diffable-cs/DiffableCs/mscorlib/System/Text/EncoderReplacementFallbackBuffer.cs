namespace System.Text;

[Token(Token = "0x2000282")]
public sealed class EncoderReplacementFallbackBuffer : EncoderFallbackBuffer
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000AF4")]
	private string _strDefault; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000AF5")]
	private int _fallbackCount; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000AF6")]
	private int _fallbackIndex; //Field offset: 0x3C

	[Token(Token = "0x17000220")]
	public virtual int Remaining
	{
		[Address(RVA = "0x114B34C", Offset = "0x114B34C", Length = "0xC")]
		[Token(Token = "0x6001548")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x114AECC", Offset = "0x114AECC", Length = "0x48")]
	[Token(Token = "0x6001543")]
	public EncoderReplacementFallbackBuffer(EncoderReplacementFallback fallback) { }

	[Address(RVA = "0x114AFBC", Offset = "0x114AFBC", Length = "0x130")]
	[Token(Token = "0x6001544")]
	public virtual bool Fallback(char charUnknown, int index) { }

	[Address(RVA = "0x114B0EC", Offset = "0x114B0EC", Length = "0x1DC")]
	[Token(Token = "0x6001545")]
	public virtual bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	[Address(RVA = "0x114B34C", Offset = "0x114B34C", Length = "0xC")]
	[Token(Token = "0x6001548")]
	public virtual int get_Remaining() { }

	[Address(RVA = "0x114B2C8", Offset = "0x114B2C8", Length = "0x54")]
	[Token(Token = "0x6001546")]
	public virtual char GetNextChar() { }

	[Address(RVA = "0x114B31C", Offset = "0x114B31C", Length = "0x30")]
	[Token(Token = "0x6001547")]
	public virtual bool MovePrevious() { }

	[Address(RVA = "0x114B358", Offset = "0x114B358", Length = "0x14")]
	[Token(Token = "0x6001549")]
	public virtual void Reset() { }

}

