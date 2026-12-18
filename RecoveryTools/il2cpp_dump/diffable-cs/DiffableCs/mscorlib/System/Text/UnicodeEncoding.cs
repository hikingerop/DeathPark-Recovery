namespace System.Text;

[Token(Token = "0x2000294")]
public class UnicodeEncoding : Encoding
{
	[Token(Token = "0x2000295")]
	private sealed class Decoder : DecoderNLS
	{
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B2A")]
		internal int lastByte; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000B2B")]
		internal char lastChar; //Field offset: 0x34

		[Token(Token = "0x17000231")]
		internal virtual bool HasState
		{
			[Address(RVA = "0x115C000", Offset = "0x115C000", Length = "0x24")]
			[Token(Token = "0x6001641")]
			internal get { } //Length: 36
		}

		[Address(RVA = "0x115BFC8", Offset = "0x115BFC8", Length = "0x10")]
		[Token(Token = "0x600163F")]
		public Decoder(UnicodeEncoding encoding) { }

		[Address(RVA = "0x115C000", Offset = "0x115C000", Length = "0x24")]
		[Token(Token = "0x6001641")]
		internal virtual bool get_HasState() { }

		[Address(RVA = "0x115BFD8", Offset = "0x115BFD8", Length = "0x28")]
		[Token(Token = "0x6001640")]
		public virtual void Reset() { }

	}

	[Token(Token = "0x4000B22")]
	internal static readonly UnicodeEncoding s_bigEndianDefault; //Field offset: 0x0
	[Token(Token = "0x4000B23")]
	internal static readonly UnicodeEncoding s_littleEndianDefault; //Field offset: 0x8
	[Token(Token = "0x4000B24")]
	private static readonly Byte[] s_bigEndianPreamble; //Field offset: 0x10
	[Token(Token = "0x4000B25")]
	private static readonly Byte[] s_littleEndianPreamble; //Field offset: 0x18
	[Token(Token = "0x4000B29")]
	private static readonly ulong highLowPatternMask; //Field offset: 0x20
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B26")]
	internal bool isThrowException; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4000B27")]
	internal bool bigEndian; //Field offset: 0x39
	[FieldOffset(Offset = "0x3A")]
	[Token(Token = "0x4000B28")]
	internal bool byteOrderMark; //Field offset: 0x3A

	[Token(Token = "0x17000230")]
	public virtual ReadOnlySpan<Byte> Preamble
	{
		[Address(RVA = "0x115B964", Offset = "0x115B964", Length = "0x18C")]
		[Token(Token = "0x6001639")]
		 get { } //Length: 396
	}

	[Address(RVA = "0x115BE74", Offset = "0x115BE74", Length = "0x154")]
	[Token(Token = "0x600163E")]
	private static UnicodeEncoding() { }

	[Address(RVA = "0x1158C88", Offset = "0x1158C88", Length = "0x74")]
	[Token(Token = "0x6001625")]
	public UnicodeEncoding(bool bigEndian, bool byteOrderMark, bool throwOnInvalidBytes) { }

	[Address(RVA = "0x1158C0C", Offset = "0x1158C0C", Length = "0x34")]
	[Token(Token = "0x6001623")]
	public UnicodeEncoding() { }

	[Address(RVA = "0x1158C40", Offset = "0x1158C40", Length = "0x48")]
	[Token(Token = "0x6001624")]
	public UnicodeEncoding(bool bigEndian, bool byteOrderMark) { }

	[Address(RVA = "0x115BCEC", Offset = "0x115BCEC", Length = "0x10C")]
	[Token(Token = "0x600163C")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x115B964", Offset = "0x115B964", Length = "0x18C")]
	[Token(Token = "0x6001639")]
	public virtual ReadOnlySpan<Byte> get_Preamble() { }

	[Address(RVA = "0x1159DB0", Offset = "0x1159DB0", Length = "0x51C")]
	[Token(Token = "0x6001632")]
	internal virtual int GetByteCount(Char* chars, int count, EncoderNLS encoder) { }

	[Address(RVA = "0x1158DBC", Offset = "0x1158DBC", Length = "0x188")]
	[Token(Token = "0x6001627")]
	public virtual int GetByteCount(Char[] chars, int index, int count) { }

	[Address(RVA = "0x1158F44", Offset = "0x1158F44", Length = "0x8C")]
	[Token(Token = "0x6001628")]
	public virtual int GetByteCount(string s) { }

	[Address(RVA = "0x1158FD0", Offset = "0x1158FD0", Length = "0xD0")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001629")]
	public virtual int GetByteCount(Char* chars, int count) { }

	[Address(RVA = "0x11590A0", Offset = "0x11590A0", Length = "0x248")]
	[Token(Token = "0x600162A")]
	public virtual int GetBytes(string s, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Address(RVA = "0x11592E8", Offset = "0x11592E8", Length = "0x274")]
	[Token(Token = "0x600162B")]
	public virtual int GetBytes(Char[] chars, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Address(RVA = "0x115955C", Offset = "0x115955C", Length = "0xF8")]
	[CLSCompliant(False)]
	[Token(Token = "0x600162C")]
	public virtual int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount) { }

	[Address(RVA = "0x115A2CC", Offset = "0x115A2CC", Length = "0x6A0")]
	[Token(Token = "0x6001633")]
	internal virtual int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount, EncoderNLS encoder) { }

	[Address(RVA = "0x1159654", Offset = "0x1159654", Length = "0x188")]
	[Token(Token = "0x600162D")]
	public virtual int GetCharCount(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x11597DC", Offset = "0x11597DC", Length = "0xD0")]
	[CLSCompliant(False)]
	[Token(Token = "0x600162E")]
	public virtual int GetCharCount(Byte* bytes, int count) { }

	[Address(RVA = "0x115A96C", Offset = "0x115A96C", Length = "0x644")]
	[Token(Token = "0x6001634")]
	internal virtual int GetCharCount(Byte* bytes, int count, DecoderNLS baseDecoder) { }

	[Address(RVA = "0x115AFB0", Offset = "0x115AFB0", Length = "0x7E0")]
	[Token(Token = "0x6001635")]
	internal virtual int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount, DecoderNLS baseDecoder) { }

	[Address(RVA = "0x1159B24", Offset = "0x1159B24", Length = "0xF8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001630")]
	public virtual int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount) { }

	[Address(RVA = "0x11598AC", Offset = "0x11598AC", Length = "0x278")]
	[Token(Token = "0x600162F")]
	public virtual int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

	[Address(RVA = "0x115B7EC", Offset = "0x115B7EC", Length = "0x5C")]
	[Token(Token = "0x6001637")]
	public virtual Decoder GetDecoder() { }

	[Address(RVA = "0x115B790", Offset = "0x115B790", Length = "0x5C")]
	[Token(Token = "0x6001636")]
	public virtual Encoder GetEncoder() { }

	[Address(RVA = "0x115BDF8", Offset = "0x115BDF8", Length = "0x7C")]
	[Token(Token = "0x600163D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x115BAF0", Offset = "0x115BAF0", Length = "0xFC")]
	[Token(Token = "0x600163A")]
	public virtual int GetMaxByteCount(int charCount) { }

	[Address(RVA = "0x115BBEC", Offset = "0x115BBEC", Length = "0x100")]
	[Token(Token = "0x600163B")]
	public virtual int GetMaxCharCount(int byteCount) { }

	[Address(RVA = "0x115B848", Offset = "0x115B848", Length = "0x11C")]
	[Token(Token = "0x6001638")]
	public virtual Byte[] GetPreamble() { }

	[Address(RVA = "0x1159C1C", Offset = "0x1159C1C", Length = "0x194")]
	[Token(Token = "0x6001631")]
	public virtual string GetString(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x1158CFC", Offset = "0x1158CFC", Length = "0xC0")]
	[Token(Token = "0x6001626")]
	internal virtual void SetDefaultFallbacks() { }

}

