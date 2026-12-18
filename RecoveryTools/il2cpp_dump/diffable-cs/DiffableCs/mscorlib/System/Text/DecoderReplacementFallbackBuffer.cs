namespace System.Text;

[Token(Token = "0x2000277")]
public sealed class DecoderReplacementFallbackBuffer : DecoderFallbackBuffer
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AD5")]
	private string _strDefault; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AD6")]
	private int _fallbackCount; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000AD7")]
	private int _fallbackIndex; //Field offset: 0x2C

	[Token(Token = "0x1700020E")]
	public virtual int Remaining
	{
		[Address(RVA = "0x1319030", Offset = "0x1319030", Length = "0xC")]
		[Token(Token = "0x60014F2")]
		 get { } //Length: 12
	}

	[Address(RVA = "0x1318EB8", Offset = "0x1318EB8", Length = "0x3C")]
	[Token(Token = "0x60014EF")]
	public DecoderReplacementFallbackBuffer(DecoderReplacementFallback fallback) { }

	[Address(RVA = "0x1318F9C", Offset = "0x1318F9C", Length = "0x40")]
	[Token(Token = "0x60014F0")]
	public virtual bool Fallback(Byte[] bytesUnknown, int index) { }

	[Address(RVA = "0x1319030", Offset = "0x1319030", Length = "0xC")]
	[Token(Token = "0x60014F2")]
	public virtual int get_Remaining() { }

	[Address(RVA = "0x1318FDC", Offset = "0x1318FDC", Length = "0x54")]
	[Token(Token = "0x60014F1")]
	public virtual char GetNextChar() { }

	[Address(RVA = "0x131904C", Offset = "0x131904C", Length = "0x18")]
	[Token(Token = "0x60014F4")]
	internal virtual int InternalFallback(Byte[] bytes, Byte* pBytes) { }

	[Address(RVA = "0x131903C", Offset = "0x131903C", Length = "0x10")]
	[Token(Token = "0x60014F3")]
	public virtual void Reset() { }

}

