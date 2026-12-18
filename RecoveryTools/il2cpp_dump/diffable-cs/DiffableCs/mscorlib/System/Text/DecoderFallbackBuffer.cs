namespace System.Text;

[Token(Token = "0x2000274")]
public abstract class DecoderFallbackBuffer
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000ACE")]
	internal Byte* byteStart; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000ACF")]
	internal Char* charEnd; //Field offset: 0x18

	[Token(Token = "0x17000209")]
	public abstract int Remaining
	{
		[Token(Token = "0x60014D1")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x131759C", Offset = "0x131759C", Length = "0x8")]
	[Token(Token = "0x60014D8")]
	protected DecoderFallbackBuffer() { }

	[Token(Token = "0x60014CF")]
	public abstract bool Fallback(Byte[] bytesUnknown, int index) { }

	[Token(Token = "0x60014D1")]
	public abstract int get_Remaining() { }

	[Token(Token = "0x60014D0")]
	public abstract char GetNextChar() { }

	[Address(RVA = "0x1317BE8", Offset = "0x1317BE8", Length = "0x15C")]
	[Token(Token = "0x60014D5")]
	internal override bool InternalFallback(Byte[] bytes, Byte* pBytes, ref Char* chars) { }

	[Address(RVA = "0x1317D44", Offset = "0x1317D44", Length = "0x13C")]
	[Token(Token = "0x60014D6")]
	internal override int InternalFallback(Byte[] bytes, Byte* pBytes) { }

	[Address(RVA = "0x131614C", Offset = "0x131614C", Length = "0x8")]
	[Token(Token = "0x60014D4")]
	internal void InternalInitialize(Byte* byteStart, Char* charEnd) { }

	[Address(RVA = "0x13163E4", Offset = "0x13163E4", Length = "0x10")]
	[Token(Token = "0x60014D3")]
	internal void InternalReset() { }

	[Address(RVA = "0x1317BC0", Offset = "0x1317BC0", Length = "0x28")]
	[Token(Token = "0x60014D2")]
	public override void Reset() { }

	[Address(RVA = "0x1317E80", Offset = "0x1317E80", Length = "0x1EC")]
	[Token(Token = "0x60014D7")]
	internal void ThrowLastBytesRecursive(Byte[] bytesUnknown) { }

}

