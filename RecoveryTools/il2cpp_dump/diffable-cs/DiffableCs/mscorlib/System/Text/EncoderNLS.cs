namespace System.Text;

[Token(Token = "0x2000280")]
internal class EncoderNLS : Encoder
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000AEE")]
	internal char _charLeftOver; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AEF")]
	private Encoding _encoding; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000AF0")]
	private bool _mustFlush; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x4000AF1")]
	internal bool _throwOnOverflow; //Field offset: 0x31
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000AF2")]
	internal int _charsUsed; //Field offset: 0x34

	[Token(Token = "0x1700021B")]
	public Encoding Encoding
	{
		[Address(RVA = "0x131B39C", Offset = "0x131B39C", Length = "0x8")]
		[Token(Token = "0x6001536")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700021D")]
	internal override bool HasState
	{
		[Address(RVA = "0x131B3AC", Offset = "0x131B3AC", Length = "0x10")]
		[Token(Token = "0x6001538")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x1700021C")]
	public bool MustFlush
	{
		[Address(RVA = "0x131B3A4", Offset = "0x131B3A4", Length = "0x8")]
		[Token(Token = "0x6001537")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13166E0", Offset = "0x13166E0", Length = "0x44")]
	[Token(Token = "0x600152E")]
	internal EncoderNLS(Encoding encoding) { }

	[Address(RVA = "0x131B3BC", Offset = "0x131B3BC", Length = "0x1B0")]
	[Token(Token = "0x6001539")]
	internal void ClearMustFlush() { }

	[Address(RVA = "0x131AF44", Offset = "0x131AF44", Length = "0x2B8")]
	[Token(Token = "0x6001534")]
	public virtual void Convert(Char[] chars, int charIndex, int charCount, Byte[] bytes, int byteIndex, int byteCount, bool flush, out int charsUsed, out int bytesUsed, out bool completed) { }

	[Address(RVA = "0x131B1FC", Offset = "0x131B1FC", Length = "0x1A0")]
	[Token(Token = "0x6001535")]
	public virtual void Convert(Char* chars, int charCount, Byte* bytes, int byteCount, bool flush, out int charsUsed, out int bytesUsed, out bool completed) { }

	[Address(RVA = "0x131B39C", Offset = "0x131B39C", Length = "0x8")]
	[Token(Token = "0x6001536")]
	public Encoding get_Encoding() { }

	[Address(RVA = "0x131B3AC", Offset = "0x131B3AC", Length = "0x10")]
	[Token(Token = "0x6001538")]
	internal override bool get_HasState() { }

	[Address(RVA = "0x131B3A4", Offset = "0x131B3A4", Length = "0x8")]
	[Token(Token = "0x6001537")]
	public bool get_MustFlush() { }

	[Address(RVA = "0x131A8F0", Offset = "0x131A8F0", Length = "0x1CC")]
	[Token(Token = "0x6001530")]
	public virtual int GetByteCount(Char[] chars, int index, int count, bool flush) { }

	[Address(RVA = "0x131AABC", Offset = "0x131AABC", Length = "0xF0")]
	[Token(Token = "0x6001531")]
	public virtual int GetByteCount(Char* chars, int count, bool flush) { }

	[Address(RVA = "0x131ABAC", Offset = "0x131ABAC", Length = "0x280")]
	[Token(Token = "0x6001532")]
	public virtual int GetBytes(Char[] chars, int charIndex, int charCount, Byte[] bytes, int byteIndex, bool flush) { }

	[Address(RVA = "0x131AE2C", Offset = "0x131AE2C", Length = "0x118")]
	[Token(Token = "0x6001533")]
	public virtual int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount, bool flush) { }

	[Address(RVA = "0x131A8D0", Offset = "0x131A8D0", Length = "0x20")]
	[Token(Token = "0x600152F")]
	public virtual void Reset() { }

}

