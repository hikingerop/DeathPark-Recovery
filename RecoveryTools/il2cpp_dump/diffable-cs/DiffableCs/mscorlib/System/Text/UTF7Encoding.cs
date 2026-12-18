namespace System.Text;

[Token(Token = "0x200028B")]
public class UTF7Encoding : Encoding
{
	[Token(Token = "0x200028C")]
	private sealed class Decoder : DecoderNLS
	{
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B14")]
		internal int bits; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000B15")]
		internal int bitCount; //Field offset: 0x34
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000B16")]
		internal bool firstByte; //Field offset: 0x38

		[Token(Token = "0x17000228")]
		internal virtual bool HasState
		{
			[Address(RVA = "0x1155584", Offset = "0x1155584", Length = "0x10")]
			[Token(Token = "0x60015EA")]
			internal get { } //Length: 16
		}

		[Address(RVA = "0x1155354", Offset = "0x1155354", Length = "0x8")]
		[Token(Token = "0x60015E8")]
		public Decoder(UTF7Encoding encoding) { }

		[Address(RVA = "0x1155584", Offset = "0x1155584", Length = "0x10")]
		[Token(Token = "0x60015EA")]
		internal virtual bool get_HasState() { }

		[Address(RVA = "0x115555C", Offset = "0x115555C", Length = "0x28")]
		[Token(Token = "0x60015E9")]
		public virtual void Reset() { }

	}

	[Token(Token = "0x200028E")]
	private sealed class DecoderUTF7Fallback : DecoderFallback
	{

		[Token(Token = "0x1700022A")]
		public virtual int MaxCharCount
		{
			[Address(RVA = "0x1155644", Offset = "0x1155644", Length = "0x8")]
			[Token(Token = "0x60015F0")]
			 get { } //Length: 8
		}

		[Address(RVA = "0x1153B70", Offset = "0x1153B70", Length = "0x8")]
		[Token(Token = "0x60015EE")]
		public DecoderUTF7Fallback() { }

		[Address(RVA = "0x11555D8", Offset = "0x11555D8", Length = "0x5C")]
		[Token(Token = "0x60015EF")]
		public virtual DecoderFallbackBuffer CreateFallbackBuffer() { }

		[Address(RVA = "0x115564C", Offset = "0x115564C", Length = "0x5C")]
		[Token(Token = "0x60015F1")]
		public virtual bool Equals(object value) { }

		[Address(RVA = "0x1155644", Offset = "0x1155644", Length = "0x8")]
		[Token(Token = "0x60015F0")]
		public virtual int get_MaxCharCount() { }

		[Address(RVA = "0x11556A8", Offset = "0x11556A8", Length = "0x8")]
		[Token(Token = "0x60015F2")]
		public virtual int GetHashCode() { }

	}

	[Token(Token = "0x200028F")]
	private sealed class DecoderUTF7FallbackBuffer : DecoderFallbackBuffer
	{
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B19")]
		private char cFallback; //Field offset: 0x20
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x4000B1A")]
		private int iCount; //Field offset: 0x24
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B1B")]
		private int iSize; //Field offset: 0x28

		[Token(Token = "0x1700022B")]
		public virtual int Remaining
		{
			[Address(RVA = "0x115570C", Offset = "0x115570C", Length = "0xC")]
			[Token(Token = "0x60015F6")]
			 get { } //Length: 12
		}

		[Address(RVA = "0x1155634", Offset = "0x1155634", Length = "0x10")]
		[Token(Token = "0x60015F3")]
		public DecoderUTF7FallbackBuffer(DecoderUTF7Fallback fallback) { }

		[Address(RVA = "0x11556B0", Offset = "0x11556B0", Length = "0x3C")]
		[Token(Token = "0x60015F4")]
		public virtual bool Fallback(Byte[] bytesUnknown, int index) { }

		[Address(RVA = "0x115570C", Offset = "0x115570C", Length = "0xC")]
		[Token(Token = "0x60015F6")]
		public virtual int get_Remaining() { }

		[Address(RVA = "0x11556EC", Offset = "0x11556EC", Length = "0x20")]
		[Token(Token = "0x60015F5")]
		public virtual char GetNextChar() { }

		[Address(RVA = "0x1155728", Offset = "0x1155728", Length = "0x74")]
		[Token(Token = "0x60015F8")]
		internal virtual int InternalFallback(Byte[] bytes, Byte* pBytes) { }

		[Address(RVA = "0x1155718", Offset = "0x1155718", Length = "0x10")]
		[Token(Token = "0x60015F7")]
		public virtual void Reset() { }

	}

	[Token(Token = "0x200028D")]
	private sealed class Encoder : EncoderNLS
	{
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000B17")]
		internal int bits; //Field offset: 0x38
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000B18")]
		internal int bitCount; //Field offset: 0x3C

		[Token(Token = "0x17000229")]
		internal virtual bool HasState
		{
			[Address(RVA = "0x11555B8", Offset = "0x11555B8", Length = "0x20")]
			[Token(Token = "0x60015ED")]
			internal get { } //Length: 32
		}

		[Address(RVA = "0x11553B8", Offset = "0x11553B8", Length = "0x8")]
		[Token(Token = "0x60015EB")]
		public Encoder(UTF7Encoding encoding) { }

		[Address(RVA = "0x11555B8", Offset = "0x11555B8", Length = "0x20")]
		[Token(Token = "0x60015ED")]
		internal virtual bool get_HasState() { }

		[Address(RVA = "0x1155594", Offset = "0x1155594", Length = "0x24")]
		[Token(Token = "0x60015EC")]
		public virtual void Reset() { }

	}

	[Token(Token = "0x4000B0F")]
	internal static readonly UTF7Encoding s_default; //Field offset: 0x0
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000B10")]
	private Byte[] _base64Bytes; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000B11")]
	private SByte[] _base64Values; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000B12")]
	private Boolean[] _directEncode; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000B13")]
	private bool _allowOptionals; //Field offset: 0x50

	[Address(RVA = "0x11554F0", Offset = "0x11554F0", Length = "0x6C")]
	[Token(Token = "0x60015E7")]
	private static UTF7Encoding() { }

	[Address(RVA = "0x1153800", Offset = "0x1153800", Length = "0x24")]
	[Token(Token = "0x60015CE")]
	public UTF7Encoding() { }

	[Address(RVA = "0x1153824", Offset = "0x1153824", Length = "0x30")]
	[Token(Token = "0x60015CF")]
	public UTF7Encoding(bool allowOptionals) { }

	[Address(RVA = "0x1153B78", Offset = "0x1153B78", Length = "0xC8")]
	[Token(Token = "0x60015D2")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x1153CAC", Offset = "0x1153CAC", Length = "0x188")]
	[Token(Token = "0x60015D4")]
	public virtual int GetByteCount(Char[] chars, int index, int count) { }

	[Address(RVA = "0x1153E34", Offset = "0x1153E34", Length = "0x8C")]
	[Token(Token = "0x60015D5")]
	public virtual int GetByteCount(string s) { }

	[Address(RVA = "0x1153EC0", Offset = "0x1153EC0", Length = "0xD0")]
	[CLSCompliant(False)]
	[Token(Token = "0x60015D6")]
	public virtual int GetByteCount(Char* chars, int count) { }

	[Address(RVA = "0x1154CA0", Offset = "0x1154CA0", Length = "0x1C")]
	[Token(Token = "0x60015DF")]
	internal virtual int GetByteCount(Char* chars, int count, EncoderNLS baseEncoder) { }

	[Address(RVA = "0x1154CBC", Offset = "0x1154CBC", Length = "0x370")]
	[Token(Token = "0x60015E0")]
	internal virtual int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount, EncoderNLS baseEncoder) { }

	[Address(RVA = "0x1153F90", Offset = "0x1153F90", Length = "0x248")]
	[Token(Token = "0x60015D7")]
	public virtual int GetBytes(string s, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Address(RVA = "0x11541D8", Offset = "0x11541D8", Length = "0x274")]
	[Token(Token = "0x60015D8")]
	public virtual int GetBytes(Char[] chars, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Address(RVA = "0x115444C", Offset = "0x115444C", Length = "0xF8")]
	[CLSCompliant(False)]
	[Token(Token = "0x60015D9")]
	public virtual int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount) { }

	[Address(RVA = "0x11546CC", Offset = "0x11546CC", Length = "0xD0")]
	[CLSCompliant(False)]
	[Token(Token = "0x60015DB")]
	public virtual int GetCharCount(Byte* bytes, int count) { }

	[Address(RVA = "0x115502C", Offset = "0x115502C", Length = "0x1C")]
	[Token(Token = "0x60015E1")]
	internal virtual int GetCharCount(Byte* bytes, int count, DecoderNLS baseDecoder) { }

	[Address(RVA = "0x1154544", Offset = "0x1154544", Length = "0x188")]
	[Token(Token = "0x60015DA")]
	public virtual int GetCharCount(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x1154A14", Offset = "0x1154A14", Length = "0xF8")]
	[CLSCompliant(False)]
	[Token(Token = "0x60015DD")]
	public virtual int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount) { }

	[Address(RVA = "0x1155048", Offset = "0x1155048", Length = "0x2B0")]
	[Token(Token = "0x60015E2")]
	internal virtual int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount, DecoderNLS baseDecoder) { }

	[Address(RVA = "0x115479C", Offset = "0x115479C", Length = "0x278")]
	[Token(Token = "0x60015DC")]
	public virtual int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

	[Address(RVA = "0x11552F8", Offset = "0x11552F8", Length = "0x5C")]
	[Token(Token = "0x60015E3")]
	public virtual Decoder GetDecoder() { }

	[Address(RVA = "0x115535C", Offset = "0x115535C", Length = "0x5C")]
	[Token(Token = "0x60015E4")]
	public virtual Encoder GetEncoder() { }

	[Address(RVA = "0x1153C40", Offset = "0x1153C40", Length = "0x6C")]
	[Token(Token = "0x60015D3")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x11553C0", Offset = "0x11553C0", Length = "0xBC")]
	[Token(Token = "0x60015E5")]
	public virtual int GetMaxByteCount(int charCount) { }

	[Address(RVA = "0x115547C", Offset = "0x115547C", Length = "0x74")]
	[Token(Token = "0x60015E6")]
	public virtual int GetMaxCharCount(int byteCount) { }

	[Address(RVA = "0x1154B0C", Offset = "0x1154B0C", Length = "0x194")]
	[Token(Token = "0x60015DE")]
	public virtual string GetString(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x1153854", Offset = "0x1153854", Length = "0x27C")]
	[Token(Token = "0x60015D0")]
	private void MakeTables() { }

	[Address(RVA = "0x1153AD0", Offset = "0x1153AD0", Length = "0xA0")]
	[Token(Token = "0x60015D1")]
	internal virtual void SetDefaultFallbacks() { }

}

