namespace System.Text;

[Token(Token = "0x2000275")]
internal class DecoderNLS : Decoder
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AD0")]
	private Encoding _encoding; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AD1")]
	private bool _mustFlush; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000AD2")]
	internal bool _throwOnOverflow; //Field offset: 0x29
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000AD3")]
	internal int _bytesUsed; //Field offset: 0x2C

	[Token(Token = "0x1700020B")]
	internal override bool HasState
	{
		[Address(RVA = "0x1318B64", Offset = "0x1318B64", Length = "0x8")]
		[Token(Token = "0x60014E4")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700020A")]
	public bool MustFlush
	{
		[Address(RVA = "0x1318B5C", Offset = "0x1318B5C", Length = "0x8")]
		[Token(Token = "0x60014E3")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1316644", Offset = "0x1316644", Length = "0x44")]
	[Token(Token = "0x60014D9")]
	internal DecoderNLS(Encoding encoding) { }

	[Address(RVA = "0x1318B6C", Offset = "0x1318B6C", Length = "0x8")]
	[Token(Token = "0x60014E5")]
	internal void ClearMustFlush() { }

	[Address(RVA = "0x13186FC", Offset = "0x13186FC", Length = "0x2BC")]
	[Token(Token = "0x60014E1")]
	public virtual void Convert(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	[Address(RVA = "0x13189B8", Offset = "0x13189B8", Length = "0x1A4")]
	[Token(Token = "0x60014E2")]
	public virtual void Convert(Byte* bytes, int byteCount, Char* chars, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	[Address(RVA = "0x1318B64", Offset = "0x1318B64", Length = "0x8")]
	[Token(Token = "0x60014E4")]
	internal override bool get_HasState() { }

	[Address(RVA = "0x1318B5C", Offset = "0x1318B5C", Length = "0x8")]
	[Token(Token = "0x60014E3")]
	public bool get_MustFlush() { }

	[Address(RVA = "0x1318084", Offset = "0x1318084", Length = "0x10")]
	[Token(Token = "0x60014DB")]
	public virtual int GetCharCount(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x1318094", Offset = "0x1318094", Length = "0x1CC")]
	[Token(Token = "0x60014DC")]
	public virtual int GetCharCount(Byte[] bytes, int index, int count, bool flush) { }

	[Address(RVA = "0x1318260", Offset = "0x1318260", Length = "0xF0")]
	[Token(Token = "0x60014DD")]
	public virtual int GetCharCount(Byte* bytes, int count, bool flush) { }

	[Address(RVA = "0x1318350", Offset = "0x1318350", Length = "0x10")]
	[Token(Token = "0x60014DE")]
	public virtual int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

	[Address(RVA = "0x1318360", Offset = "0x1318360", Length = "0x284")]
	[Token(Token = "0x60014DF")]
	public virtual int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex, bool flush) { }

	[Address(RVA = "0x13185E4", Offset = "0x13185E4", Length = "0x118")]
	[Token(Token = "0x60014E0")]
	public virtual int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount, bool flush) { }

	[Address(RVA = "0x131806C", Offset = "0x131806C", Length = "0x18")]
	[Token(Token = "0x60014DA")]
	public virtual void Reset() { }

}

