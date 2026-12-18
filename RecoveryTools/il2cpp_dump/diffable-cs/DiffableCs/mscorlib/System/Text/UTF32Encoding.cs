namespace System.Text;

[Token(Token = "0x2000289")]
public sealed class UTF32Encoding : Encoding
{
	[Token(Token = "0x200028A")]
	private sealed class UTF32Decoder : DecoderNLS
	{
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B0D")]
		internal int iChar; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000B0E")]
		internal int readByteCount; //Field offset: 0x34

		[Token(Token = "0x17000227")]
		internal virtual bool HasState
		{
			[Address(RVA = "0x11537F0", Offset = "0x11537F0", Length = "0x10")]
			[Token(Token = "0x60015CD")]
			internal get { } //Length: 16
		}

		[Address(RVA = "0x1153084", Offset = "0x1153084", Length = "0x8")]
		[Token(Token = "0x60015CB")]
		public UTF32Decoder(UTF32Encoding encoding) { }

		[Address(RVA = "0x11537F0", Offset = "0x11537F0", Length = "0x10")]
		[Token(Token = "0x60015CD")]
		internal virtual bool get_HasState() { }

		[Address(RVA = "0x11537D0", Offset = "0x11537D0", Length = "0x20")]
		[Token(Token = "0x60015CC")]
		public virtual void Reset() { }

	}

	[Token(Token = "0x4000B06")]
	internal static readonly UTF32Encoding s_default; //Field offset: 0x0
	[Token(Token = "0x4000B07")]
	internal static readonly UTF32Encoding s_bigEndianDefault; //Field offset: 0x8
	[Token(Token = "0x4000B08")]
	private static readonly Byte[] s_bigEndianPreamble; //Field offset: 0x10
	[Token(Token = "0x4000B09")]
	private static readonly Byte[] s_littleEndianPreamble; //Field offset: 0x18
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B0A")]
	private bool _emitUTF32ByteOrderMark; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4000B0B")]
	private bool _isThrowException; //Field offset: 0x39
	[FieldOffset(Offset = "0x3A")]
	[Token(Token = "0x4000B0C")]
	private bool _bigEndian; //Field offset: 0x3A

	[Token(Token = "0x17000226")]
	public virtual ReadOnlySpan<Byte> Preamble
	{
		[Address(RVA = "0x11533D0", Offset = "0x11533D0", Length = "0x18C")]
		[Token(Token = "0x60015C7")]
		 get { } //Length: 396
	}

	[Address(RVA = "0x1153694", Offset = "0x1153694", Length = "0x13C")]
	[Token(Token = "0x60015CA")]
	private static UTF32Encoding() { }

	[Address(RVA = "0x11510EC", Offset = "0x11510EC", Length = "0x6C")]
	[Token(Token = "0x60015AE")]
	public UTF32Encoding(bool bigEndian, bool byteOrderMark, bool throwOnInvalidCharacters) { }

	[Address(RVA = "0x11510C4", Offset = "0x11510C4", Length = "0x28")]
	[Token(Token = "0x60015AC")]
	public UTF32Encoding() { }

	[Address(RVA = "0x1151158", Offset = "0x1151158", Length = "0x40")]
	[Token(Token = "0x60015AD")]
	public UTF32Encoding(bool bigEndian, bool byteOrderMark) { }

	[Address(RVA = "0x115355C", Offset = "0x115355C", Length = "0xBC")]
	[Token(Token = "0x60015C8")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x11533D0", Offset = "0x11533D0", Length = "0x18C")]
	[Token(Token = "0x60015C7")]
	public virtual ReadOnlySpan<Byte> get_Preamble() { }

	[Address(RVA = "0x115224C", Offset = "0x115224C", Length = "0x2B0")]
	[Token(Token = "0x60015BB")]
	internal virtual int GetByteCount(Char* chars, int count, EncoderNLS encoder) { }

	[Address(RVA = "0x1151258", Offset = "0x1151258", Length = "0x188")]
	[Token(Token = "0x60015B0")]
	public virtual int GetByteCount(Char[] chars, int index, int count) { }

	[Address(RVA = "0x11513E0", Offset = "0x11513E0", Length = "0x8C")]
	[Token(Token = "0x60015B1")]
	public virtual int GetByteCount(string s) { }

	[Address(RVA = "0x115146C", Offset = "0x115146C", Length = "0xD0")]
	[CLSCompliant(False)]
	[Token(Token = "0x60015B2")]
	public virtual int GetByteCount(Char* chars, int count) { }

	[Address(RVA = "0x11524FC", Offset = "0x11524FC", Length = "0x3A8")]
	[Token(Token = "0x60015BC")]
	internal virtual int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount, EncoderNLS encoder) { }

	[Address(RVA = "0x115153C", Offset = "0x115153C", Length = "0x248")]
	[Token(Token = "0x60015B3")]
	public virtual int GetBytes(string s, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Address(RVA = "0x11519F8", Offset = "0x11519F8", Length = "0xF8")]
	[CLSCompliant(False)]
	[Token(Token = "0x60015B5")]
	public virtual int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount) { }

	[Address(RVA = "0x1151784", Offset = "0x1151784", Length = "0x274")]
	[Token(Token = "0x60015B4")]
	public virtual int GetBytes(Char[] chars, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Address(RVA = "0x1151C78", Offset = "0x1151C78", Length = "0xD0")]
	[CLSCompliant(False)]
	[Token(Token = "0x60015B7")]
	public virtual int GetCharCount(Byte* bytes, int count) { }

	[Address(RVA = "0x11528C0", Offset = "0x11528C0", Length = "0x344")]
	[Token(Token = "0x60015BD")]
	internal virtual int GetCharCount(Byte* bytes, int count, DecoderNLS baseDecoder) { }

	[Address(RVA = "0x1151AF0", Offset = "0x1151AF0", Length = "0x188")]
	[Token(Token = "0x60015B6")]
	public virtual int GetCharCount(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x1151D48", Offset = "0x1151D48", Length = "0x278")]
	[Token(Token = "0x60015B8")]
	public virtual int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

	[Address(RVA = "0x1151FC0", Offset = "0x1151FC0", Length = "0xF8")]
	[CLSCompliant(False)]
	[Token(Token = "0x60015B9")]
	public virtual int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount) { }

	[Address(RVA = "0x1152C04", Offset = "0x1152C04", Length = "0x404")]
	[Token(Token = "0x60015BE")]
	internal virtual int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount, DecoderNLS baseDecoder) { }

	[Address(RVA = "0x1153028", Offset = "0x1153028", Length = "0x5C")]
	[Token(Token = "0x60015C2")]
	public virtual Decoder GetDecoder() { }

	[Address(RVA = "0x115308C", Offset = "0x115308C", Length = "0x5C")]
	[Token(Token = "0x60015C3")]
	public virtual Encoder GetEncoder() { }

	[Address(RVA = "0x1153618", Offset = "0x1153618", Length = "0x7C")]
	[Token(Token = "0x60015C9")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1153008", Offset = "0x1153008", Length = "0x14")]
	[Token(Token = "0x60015C0")]
	private char GetHighSurrogate(uint iChar) { }

	[Address(RVA = "0x115301C", Offset = "0x115301C", Length = "0xC")]
	[Token(Token = "0x60015C1")]
	private char GetLowSurrogate(uint iChar) { }

	[Address(RVA = "0x11530E8", Offset = "0x11530E8", Length = "0xFC")]
	[Token(Token = "0x60015C4")]
	public virtual int GetMaxByteCount(int charCount) { }

	[Address(RVA = "0x11531E4", Offset = "0x11531E4", Length = "0xC8")]
	[Token(Token = "0x60015C5")]
	public virtual int GetMaxCharCount(int byteCount) { }

	[Address(RVA = "0x11532AC", Offset = "0x11532AC", Length = "0x124")]
	[Token(Token = "0x60015C6")]
	public virtual Byte[] GetPreamble() { }

	[Address(RVA = "0x11520B8", Offset = "0x11520B8", Length = "0x194")]
	[Token(Token = "0x60015BA")]
	public virtual string GetString(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x11528A4", Offset = "0x11528A4", Length = "0x1C")]
	[Token(Token = "0x60015BF")]
	private uint GetSurrogate(char cHigh, char cLow) { }

	[Address(RVA = "0x1151198", Offset = "0x1151198", Length = "0xC0")]
	[Token(Token = "0x60015AF")]
	internal virtual void SetDefaultFallbacks() { }

}

