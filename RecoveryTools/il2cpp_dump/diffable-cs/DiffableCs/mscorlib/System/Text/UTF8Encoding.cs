namespace System.Text;

[Token(Token = "0x2000290")]
public class UTF8Encoding : Encoding
{
	[Token(Token = "0x2000293")]
	private sealed class UTF8Decoder : DecoderNLS
	{
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B21")]
		internal int bits; //Field offset: 0x30

		[Token(Token = "0x1700022F")]
		internal virtual bool HasState
		{
			[Address(RVA = "0x1158BFC", Offset = "0x1158BFC", Length = "0x10")]
			[Token(Token = "0x6001622")]
			internal get { } //Length: 16
		}

		[Address(RVA = "0x115839C", Offset = "0x115839C", Length = "0x8")]
		[Token(Token = "0x6001620")]
		public UTF8Decoder(UTF8Encoding encoding) { }

		[Address(RVA = "0x1158BFC", Offset = "0x1158BFC", Length = "0x10")]
		[Token(Token = "0x6001622")]
		internal virtual bool get_HasState() { }

		[Address(RVA = "0x1158BDC", Offset = "0x1158BDC", Length = "0x20")]
		[Token(Token = "0x6001621")]
		public virtual void Reset() { }

	}

	[Token(Token = "0x2000292")]
	private sealed class UTF8Encoder : EncoderNLS
	{
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000B20")]
		internal int surrogateChar; //Field offset: 0x38

		[Token(Token = "0x1700022E")]
		internal virtual bool HasState
		{
			[Address(RVA = "0x1158BCC", Offset = "0x1158BCC", Length = "0x10")]
			[Token(Token = "0x600161F")]
			internal get { } //Length: 16
		}

		[Address(RVA = "0x1158400", Offset = "0x1158400", Length = "0x8")]
		[Token(Token = "0x600161D")]
		public UTF8Encoder(UTF8Encoding encoding) { }

		[Address(RVA = "0x1158BCC", Offset = "0x1158BCC", Length = "0x10")]
		[Token(Token = "0x600161F")]
		internal virtual bool get_HasState() { }

		[Address(RVA = "0x1158BAC", Offset = "0x1158BAC", Length = "0x20")]
		[Token(Token = "0x600161E")]
		public virtual void Reset() { }

	}

	[Token(Token = "0x2000291")]
	public sealed class UTF8EncodingSealed : UTF8Encoding
	{

		[Token(Token = "0x1700022D")]
		public virtual ReadOnlySpan<Byte> Preamble
		{
			[Address(RVA = "0x1158AC0", Offset = "0x1158AC0", Length = "0xEC")]
			[Token(Token = "0x600161C")]
			 get { } //Length: 236
		}

		[Address(RVA = "0x1158A48", Offset = "0x1158A48", Length = "0x78")]
		[Token(Token = "0x600161B")]
		public UTF8EncodingSealed(bool encoderShouldEmitUTF8Identifier) { }

		[Address(RVA = "0x1158AC0", Offset = "0x1158AC0", Length = "0xEC")]
		[Token(Token = "0x600161C")]
		public virtual ReadOnlySpan<Byte> get_Preamble() { }

	}

	[Token(Token = "0x4000B1C")]
	internal static readonly UTF8EncodingSealed s_default; //Field offset: 0x0
	[Token(Token = "0x4000B1D")]
	internal static readonly Byte[] s_preamble; //Field offset: 0x8
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B1E")]
	internal readonly bool _emitUTF8Identifier; //Field offset: 0x38
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4000B1F")]
	private bool _isThrowException; //Field offset: 0x39

	[Token(Token = "0x1700022C")]
	public virtual ReadOnlySpan<Byte> Preamble
	{
		[Address(RVA = "0x11586EC", Offset = "0x11586EC", Length = "0x16C")]
		[Token(Token = "0x6001617")]
		 get { } //Length: 364
	}

	[Address(RVA = "0x1158980", Offset = "0x1158980", Length = "0xC8")]
	[Token(Token = "0x600161A")]
	private static UTF8Encoding() { }

	[Address(RVA = "0x11557EC", Offset = "0x11557EC", Length = "0x50")]
	[Token(Token = "0x60015FB")]
	public UTF8Encoding(bool encoderShouldEmitUTF8Identifier, bool throwOnInvalidBytes) { }

	[Address(RVA = "0x115579C", Offset = "0x115579C", Length = "0x20")]
	[Token(Token = "0x60015F9")]
	public UTF8Encoding() { }

	[Address(RVA = "0x11557BC", Offset = "0x11557BC", Length = "0x30")]
	[Token(Token = "0x60015FA")]
	public UTF8Encoding(bool encoderShouldEmitUTF8Identifier) { }

	[Address(RVA = "0x1158858", Offset = "0x1158858", Length = "0xC8")]
	[Token(Token = "0x6001618")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x11580E0", Offset = "0x11580E0", Length = "0x6C")]
	[Token(Token = "0x600160F")]
	private bool FallbackInvalidByteSequence(ref Byte* pSrc, int ch, DecoderFallbackBuffer fallback, ref Char* pTarget) { }

	[Address(RVA = "0x1157A4C", Offset = "0x1157A4C", Length = "0x40")]
	[Token(Token = "0x6001610")]
	private int FallbackInvalidByteSequence(Byte* pSrc, int ch, DecoderFallbackBuffer fallback) { }

	[Address(RVA = "0x11586EC", Offset = "0x11586EC", Length = "0x16C")]
	[Token(Token = "0x6001617")]
	public virtual ReadOnlySpan<Byte> get_Preamble() { }

	[Address(RVA = "0x11558FC", Offset = "0x11558FC", Length = "0x188")]
	[Token(Token = "0x60015FD")]
	public virtual int GetByteCount(Char[] chars, int index, int count) { }

	[Address(RVA = "0x1155A84", Offset = "0x1155A84", Length = "0x8C")]
	[Token(Token = "0x60015FE")]
	public virtual int GetByteCount(string chars) { }

	[Address(RVA = "0x1155B10", Offset = "0x1155B10", Length = "0xD0")]
	[CLSCompliant(False)]
	[Token(Token = "0x60015FF")]
	public virtual int GetByteCount(Char* chars, int count) { }

	[Address(RVA = "0x11568F0", Offset = "0x11568F0", Length = "0x5AC")]
	[Token(Token = "0x6001608")]
	internal virtual int GetByteCount(Char* chars, int count, EncoderNLS baseEncoder) { }

	[Address(RVA = "0x1155BE0", Offset = "0x1155BE0", Length = "0x248")]
	[Token(Token = "0x6001600")]
	public virtual int GetBytes(string s, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Address(RVA = "0x1155E28", Offset = "0x1155E28", Length = "0x274")]
	[Token(Token = "0x6001601")]
	public virtual int GetBytes(Char[] chars, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Address(RVA = "0x115609C", Offset = "0x115609C", Length = "0xF8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001602")]
	public virtual int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount) { }

	[Address(RVA = "0x1156EC4", Offset = "0x1156EC4", Length = "0x6E4")]
	[Token(Token = "0x600160C")]
	internal virtual int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount, EncoderNLS baseEncoder) { }

	[Address(RVA = "0x115814C", Offset = "0x115814C", Length = "0x1F4")]
	[Token(Token = "0x6001611")]
	private Byte[] GetBytesUnknown(ref Byte* pSrc, int ch) { }

	[Address(RVA = "0x115631C", Offset = "0x115631C", Length = "0xD0")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001604")]
	public virtual int GetCharCount(Byte* bytes, int count) { }

	[Address(RVA = "0x11575A8", Offset = "0x11575A8", Length = "0x4A4")]
	[Token(Token = "0x600160D")]
	internal virtual int GetCharCount(Byte* bytes, int count, DecoderNLS baseDecoder) { }

	[Address(RVA = "0x1156194", Offset = "0x1156194", Length = "0x188")]
	[Token(Token = "0x6001603")]
	public virtual int GetCharCount(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x11563EC", Offset = "0x11563EC", Length = "0x278")]
	[Token(Token = "0x6001605")]
	public virtual int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

	[Address(RVA = "0x1157A8C", Offset = "0x1157A8C", Length = "0x654")]
	[Token(Token = "0x600160E")]
	internal virtual int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount, DecoderNLS baseDecoder) { }

	[Address(RVA = "0x1156664", Offset = "0x1156664", Length = "0xF8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6001606")]
	public virtual int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount) { }

	[Address(RVA = "0x1158340", Offset = "0x1158340", Length = "0x5C")]
	[Token(Token = "0x6001612")]
	public virtual Decoder GetDecoder() { }

	[Address(RVA = "0x11583A4", Offset = "0x11583A4", Length = "0x5C")]
	[Token(Token = "0x6001613")]
	public virtual Encoder GetEncoder() { }

	[Address(RVA = "0x1158920", Offset = "0x1158920", Length = "0x60")]
	[Token(Token = "0x6001619")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1158408", Offset = "0x1158408", Length = "0xFC")]
	[Token(Token = "0x6001614")]
	public virtual int GetMaxByteCount(int charCount) { }

	[Address(RVA = "0x1158504", Offset = "0x1158504", Length = "0xFC")]
	[Token(Token = "0x6001615")]
	public virtual int GetMaxCharCount(int byteCount) { }

	[Address(RVA = "0x1158600", Offset = "0x1158600", Length = "0xEC")]
	[Token(Token = "0x6001616")]
	public virtual Byte[] GetPreamble() { }

	[Address(RVA = "0x115675C", Offset = "0x115675C", Length = "0x194")]
	[Token(Token = "0x6001607")]
	public virtual string GetString(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x1156E9C", Offset = "0x1156E9C", Length = "0x14")]
	[Token(Token = "0x600160B")]
	private static bool InRange(int ch, int start, int end) { }

	[Address(RVA = "0x1156EB0", Offset = "0x1156EB0", Length = "0xC")]
	[Token(Token = "0x6001609")]
	private static int PtrDiff(Char* a, Char* b) { }

	[Address(RVA = "0x1156EBC", Offset = "0x1156EBC", Length = "0x8")]
	[Token(Token = "0x600160A")]
	private static int PtrDiff(Byte* a, Byte* b) { }

	[Address(RVA = "0x115583C", Offset = "0x115583C", Length = "0xC0")]
	[Token(Token = "0x60015FC")]
	internal virtual void SetDefaultFallbacks() { }

}

