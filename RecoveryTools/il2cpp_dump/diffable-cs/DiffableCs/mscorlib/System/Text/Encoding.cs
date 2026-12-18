namespace System.Text;

[ComVisible(True)]
[Token(Token = "0x2000298")]
public abstract class Encoding : ICloneable
{
	[Token(Token = "0x200029A")]
	public class DefaultDecoder : Decoder, ISerializable, IObjectReference
	{
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B44")]
		private Encoding m_encoding; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B45")]
		private bool m_hasInitializedEncoding; //Field offset: 0x28

		[Address(RVA = "0x116000C", Offset = "0x116000C", Length = "0x30")]
		[Token(Token = "0x60016A4")]
		public DefaultDecoder(Encoding encoding) { }

		[Address(RVA = "0x1160EB8", Offset = "0x1160EB8", Length = "0x2AC")]
		[Token(Token = "0x60016A5")]
		internal DefaultDecoder(SerializationInfo info, StreamingContext context) { }

		[Address(RVA = "0x1161250", Offset = "0x1161250", Length = "0x10")]
		[Token(Token = "0x60016A8")]
		public virtual int GetCharCount(Byte[] bytes, int index, int count) { }

		[Address(RVA = "0x1161260", Offset = "0x1161260", Length = "0x20")]
		[Token(Token = "0x60016A9")]
		public virtual int GetCharCount(Byte[] bytes, int index, int count, bool flush) { }

		[Address(RVA = "0x1161280", Offset = "0x1161280", Length = "0x20")]
		[Token(Token = "0x60016AA")]
		public virtual int GetCharCount(Byte* bytes, int count, bool flush) { }

		[Address(RVA = "0x11612A0", Offset = "0x11612A0", Length = "0x10")]
		[Token(Token = "0x60016AB")]
		public virtual int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

		[Address(RVA = "0x11612B0", Offset = "0x11612B0", Length = "0x20")]
		[Token(Token = "0x60016AC")]
		public virtual int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex, bool flush) { }

		[Address(RVA = "0x11612D0", Offset = "0x11612D0", Length = "0x20")]
		[Token(Token = "0x60016AD")]
		public virtual int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount, bool flush) { }

		[Address(RVA = "0x1161164", Offset = "0x1161164", Length = "0x4C")]
		[Token(Token = "0x60016A6")]
		public override object GetRealObject(StreamingContext context) { }

		[Address(RVA = "0x11611B0", Offset = "0x11611B0", Length = "0xA0")]
		[Token(Token = "0x60016A7")]
		private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	}

	[Token(Token = "0x2000299")]
	public class DefaultEncoder : Encoder, ISerializable, IObjectReference
	{
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B41")]
		private Encoding m_encoding; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B42")]
		private bool m_hasInitializedEncoding; //Field offset: 0x28
		[FieldOffset(Offset = "0x2A")]
		[Token(Token = "0x4000B43")]
		internal char charLeftOver; //Field offset: 0x2A

		[Address(RVA = "0x11602E0", Offset = "0x11602E0", Length = "0x30")]
		[Token(Token = "0x600169C")]
		public DefaultEncoder(Encoding encoding) { }

		[Address(RVA = "0x11609BC", Offset = "0x11609BC", Length = "0x328")]
		[Token(Token = "0x600169D")]
		internal DefaultEncoder(SerializationInfo info, StreamingContext context) { }

		[Address(RVA = "0x1160E3C", Offset = "0x1160E3C", Length = "0x1C")]
		[Token(Token = "0x60016A0")]
		public virtual int GetByteCount(Char[] chars, int index, int count, bool flush) { }

		[Address(RVA = "0x1160E58", Offset = "0x1160E58", Length = "0x20")]
		[Token(Token = "0x60016A1")]
		public virtual int GetByteCount(Char* chars, int count, bool flush) { }

		[Address(RVA = "0x1160E78", Offset = "0x1160E78", Length = "0x20")]
		[Token(Token = "0x60016A2")]
		public virtual int GetBytes(Char[] chars, int charIndex, int charCount, Byte[] bytes, int byteIndex, bool flush) { }

		[Address(RVA = "0x1160E98", Offset = "0x1160E98", Length = "0x20")]
		[Token(Token = "0x60016A3")]
		public virtual int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount, bool flush) { }

		[Address(RVA = "0x1160CE4", Offset = "0x1160CE4", Length = "0xB8")]
		[Token(Token = "0x600169E")]
		public override object GetRealObject(StreamingContext context) { }

		[Address(RVA = "0x1160D9C", Offset = "0x1160D9C", Length = "0xA0")]
		[Token(Token = "0x600169F")]
		private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	}

	[Token(Token = "0x200029C")]
	public class EncodingByteBuffer
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B50")]
		private Byte* bytes; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B51")]
		private Byte* byteStart; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B52")]
		private Byte* byteEnd; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B53")]
		private Char* chars; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B54")]
		private Char* charStart; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000B55")]
		private Char* charEnd; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000B56")]
		private int byteCountResult; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000B57")]
		private Encoding enc; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000B58")]
		private EncoderNLS encoder; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000B59")]
		internal EncoderFallbackBuffer fallbackBuffer; //Field offset: 0x58

		[Token(Token = "0x17000248")]
		internal int CharsUsed
		{
			[Address(RVA = "0x116196C", Offset = "0x116196C", Length = "0x18")]
			[Token(Token = "0x60016C0")]
			internal get { } //Length: 24
		}

		[Token(Token = "0x17000249")]
		internal int Count
		{
			[Address(RVA = "0x1161984", Offset = "0x1161984", Length = "0x8")]
			[Token(Token = "0x60016C1")]
			internal get { } //Length: 8
		}

		[Token(Token = "0x17000247")]
		internal bool MoreData
		{
			[Address(RVA = "0x11618D8", Offset = "0x11618D8", Length = "0x48")]
			[Token(Token = "0x60016BE")]
			internal get { } //Length: 72
		}

		[Address(RVA = "0x11615C0", Offset = "0x11615C0", Length = "0x1F4")]
		[Token(Token = "0x60016B8")]
		internal EncodingByteBuffer(Encoding inEncoding, EncoderNLS inEncoder, Byte* inByteStart, int inByteCount, Char* inCharStart, int inCharCount) { }

		[Address(RVA = "0x11617B4", Offset = "0x11617B4", Length = "0x50")]
		[Token(Token = "0x60016B9")]
		internal bool AddByte(byte b, int moreBytesExpected) { }

		[Address(RVA = "0x1161880", Offset = "0x1161880", Length = "0x8")]
		[Token(Token = "0x60016BA")]
		internal bool AddByte(byte b1) { }

		[Address(RVA = "0x1161888", Offset = "0x1161888", Length = "0x8")]
		[Token(Token = "0x60016BB")]
		internal bool AddByte(byte b1, byte b2) { }

		[Address(RVA = "0x1161890", Offset = "0x1161890", Length = "0x48")]
		[Token(Token = "0x60016BC")]
		internal bool AddByte(byte b1, byte b2, int moreBytesExpected) { }

		[Address(RVA = "0x116196C", Offset = "0x116196C", Length = "0x18")]
		[Token(Token = "0x60016C0")]
		internal int get_CharsUsed() { }

		[Address(RVA = "0x1161984", Offset = "0x1161984", Length = "0x8")]
		[Token(Token = "0x60016C1")]
		internal int get_Count() { }

		[Address(RVA = "0x11618D8", Offset = "0x11618D8", Length = "0x48")]
		[Token(Token = "0x60016BE")]
		internal bool get_MoreData() { }

		[Address(RVA = "0x1161920", Offset = "0x1161920", Length = "0x4C")]
		[Token(Token = "0x60016BF")]
		internal char GetNextChar() { }

		[Address(RVA = "0x1161804", Offset = "0x1161804", Length = "0x7C")]
		[Token(Token = "0x60016BD")]
		internal void MovePrevious(bool bThrow) { }

	}

	[Token(Token = "0x200029B")]
	public class EncodingCharBuffer
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000B46")]
		private Char* chars; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000B47")]
		private Char* charStart; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000B48")]
		private Char* charEnd; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000B49")]
		private int charCountResult; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000B4A")]
		private Encoding enc; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000B4B")]
		private DecoderNLS decoder; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000B4C")]
		private Byte* byteStart; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000B4D")]
		private Byte* byteEnd; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000B4E")]
		private Byte* bytes; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000B4F")]
		private DecoderFallbackBuffer fallbackBuffer; //Field offset: 0x58

		[Token(Token = "0x17000245")]
		internal int BytesUsed
		{
			[Address(RVA = "0x1161450", Offset = "0x1161450", Length = "0x10")]
			[Token(Token = "0x60016B4")]
			internal get { } //Length: 16
		}

		[Token(Token = "0x17000246")]
		internal int Count
		{
			[Address(RVA = "0x11615B8", Offset = "0x11615B8", Length = "0x8")]
			[Token(Token = "0x60016B7")]
			internal get { } //Length: 8
		}

		[Token(Token = "0x17000244")]
		internal bool MoreData
		{
			[Address(RVA = "0x116141C", Offset = "0x116141C", Length = "0x10")]
			[Token(Token = "0x60016B2")]
			internal get { } //Length: 16
		}

		[Address(RVA = "0x11612F0", Offset = "0x11612F0", Length = "0xA8")]
		[Token(Token = "0x60016AE")]
		internal EncodingCharBuffer(Encoding enc, DecoderNLS decoder, Char* charStart, int charCount, Byte* byteStart, int byteCount) { }

		[Address(RVA = "0x1161398", Offset = "0x1161398", Length = "0x6C")]
		[Token(Token = "0x60016AF")]
		internal bool AddChar(char ch, int numBytes) { }

		[Address(RVA = "0x1161404", Offset = "0x1161404", Length = "0x8")]
		[Token(Token = "0x60016B0")]
		internal bool AddChar(char ch) { }

		[Address(RVA = "0x116140C", Offset = "0x116140C", Length = "0x10")]
		[Token(Token = "0x60016B1")]
		internal void AdjustBytes(int count) { }

		[Address(RVA = "0x1161460", Offset = "0x1161460", Length = "0x78")]
		[Token(Token = "0x60016B5")]
		internal bool Fallback(byte fallbackByte) { }

		[Address(RVA = "0x11614D8", Offset = "0x11614D8", Length = "0xE0")]
		[Token(Token = "0x60016B6")]
		internal bool Fallback(Byte[] byteBuffer) { }

		[Address(RVA = "0x1161450", Offset = "0x1161450", Length = "0x10")]
		[Token(Token = "0x60016B4")]
		internal int get_BytesUsed() { }

		[Address(RVA = "0x11615B8", Offset = "0x11615B8", Length = "0x8")]
		[Token(Token = "0x60016B7")]
		internal int get_Count() { }

		[Address(RVA = "0x116141C", Offset = "0x116141C", Length = "0x10")]
		[Token(Token = "0x60016B2")]
		internal bool get_MoreData() { }

		[Address(RVA = "0x116142C", Offset = "0x116142C", Length = "0x24")]
		[Token(Token = "0x60016B3")]
		internal byte GetNextByte() { }

	}

	[Token(Token = "0x4000B31")]
	private static Encoding defaultEncoding; //Field offset: 0x0
	[Token(Token = "0x4000B32")]
	private static Encoding unicodeEncoding; //Field offset: 0x8
	[Token(Token = "0x4000B33")]
	private static Encoding bigEndianUnicode; //Field offset: 0x10
	[Token(Token = "0x4000B34")]
	private static Encoding utf7Encoding; //Field offset: 0x18
	[Token(Token = "0x4000B35")]
	private static Encoding utf8Encoding; //Field offset: 0x20
	[Token(Token = "0x4000B36")]
	private static Encoding utf32Encoding; //Field offset: 0x28
	[Token(Token = "0x4000B37")]
	private static Encoding asciiEncoding; //Field offset: 0x30
	[Token(Token = "0x4000B38")]
	private static Encoding latin1Encoding; //Field offset: 0x38
	[Token(Token = "0x4000B39")]
	private static Dictionary<Int32, Encoding> encodings; //Field offset: 0x40
	[Token(Token = "0x4000B40")]
	private static object s_InternalSyncObject; //Field offset: 0x48
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000B3A")]
	internal int m_codePage; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000B3B")]
	internal CodePageDataItem dataItem; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000B3C")]
	internal bool m_deserializedFromEverett; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4000B3D")]
	private bool m_isReadOnly; //Field offset: 0x21
	[FieldOffset(Offset = "0x28")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4000B3E")]
	internal EncoderFallback encoderFallback; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[OptionalField(VersionAdded = 2)]
	[Token(Token = "0x4000B3F")]
	internal DecoderFallback decoderFallback; //Field offset: 0x30

	[Token(Token = "0x1700023B")]
	public static Encoding ASCII
	{
		[Address(RVA = "0x115E444", Offset = "0x115E444", Length = "0xA0")]
		[Token(Token = "0x600166C")]
		 get { } //Length: 160
	}

	[Token(Token = "0x17000240")]
	public static Encoding BigEndianUnicode
	{
		[Address(RVA = "0x115E254", Offset = "0x115E254", Length = "0xA8")]
		[Token(Token = "0x600168E")]
		 get { } //Length: 168
	}

	[Token(Token = "0x1700023D")]
	public override int CodePage
	{
		[Address(RVA = "0x115FFA0", Offset = "0x115FFA0", Length = "0x8")]
		[Token(Token = "0x6001683")]
		 get { } //Length: 8
	}

	[ComVisible(False)]
	[Token(Token = "0x17000239")]
	public DecoderFallback DecoderFallback
	{
		[Address(RVA = "0x115F16C", Offset = "0x115F16C", Length = "0x8")]
		[Token(Token = "0x6001668")]
		 get { } //Length: 8
		[Address(RVA = "0x115EE04", Offset = "0x115EE04", Length = "0xBC")]
		[Token(Token = "0x6001669")]
		 set { } //Length: 188
	}

	[Token(Token = "0x1700023E")]
	public static Encoding Default
	{
		[Address(RVA = "0x115E130", Offset = "0x115E130", Length = "0x7C")]
		[Token(Token = "0x6001687")]
		 get { } //Length: 124
	}

	[ComVisible(False)]
	[Token(Token = "0x17000238")]
	public EncoderFallback EncoderFallback
	{
		[Address(RVA = "0x115F164", Offset = "0x115F164", Length = "0x8")]
		[Token(Token = "0x6001666")]
		 get { } //Length: 8
		[Address(RVA = "0x115ED48", Offset = "0x115ED48", Length = "0xBC")]
		[Token(Token = "0x6001667")]
		 set { } //Length: 188
	}

	[Token(Token = "0x17000236")]
	public override string EncodingName
	{
		[Address(RVA = "0x115F128", Offset = "0x115F128", Length = "0xC")]
		[Token(Token = "0x6001664")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000234")]
	private static object InternalSyncObject
	{
		[Address(RVA = "0x115D858", Offset = "0x115D858", Length = "0x98")]
		[Token(Token = "0x600165D")]
		private get { } //Length: 152
	}

	[ComVisible(False)]
	[Token(Token = "0x1700023A")]
	public bool IsReadOnly
	{
		[Address(RVA = "0x115F1FC", Offset = "0x115F1FC", Length = "0x8")]
		[Token(Token = "0x600166B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700023C")]
	private static Encoding Latin1
	{
		[Address(RVA = "0x115E4E4", Offset = "0x115E4E4", Length = "0xA0")]
		[Token(Token = "0x600166D")]
		private get { } //Length: 160
	}

	[Token(Token = "0x17000235")]
	public override ReadOnlySpan<Byte> Preamble
	{
		[Address(RVA = "0x115EFB4", Offset = "0x115EFB4", Length = "0x54")]
		[Token(Token = "0x6001662")]
		 get { } //Length: 84
	}

	[Token(Token = "0x1700023F")]
	public static Encoding Unicode
	{
		[Address(RVA = "0x115E1AC", Offset = "0x115E1AC", Length = "0xA8")]
		[Token(Token = "0x600168D")]
		 get { } //Length: 168
	}

	[Token(Token = "0x17000243")]
	public static Encoding UTF32
	{
		[Address(RVA = "0x115E39C", Offset = "0x115E39C", Length = "0xA8")]
		[Token(Token = "0x6001691")]
		 get { } //Length: 168
	}

	[Token(Token = "0x17000241")]
	public static Encoding UTF7
	{
		[Address(RVA = "0x115E2FC", Offset = "0x115E2FC", Length = "0xA0")]
		[Token(Token = "0x600168F")]
		 get { } //Length: 160
	}

	[Token(Token = "0x17000242")]
	public static Encoding UTF8
	{
		[Address(RVA = "0x115CF78", Offset = "0x115CF78", Length = "0xA4")]
		[Token(Token = "0x6001690")]
		 get { } //Length: 164
	}

	[Token(Token = "0x17000237")]
	public override string WebName
	{
		[Address(RVA = "0x115F134", Offset = "0x115F134", Length = "0x30")]
		[Token(Token = "0x6001665")]
		 get { } //Length: 48
	}

	[Address(RVA = "0x115D120", Offset = "0x115D120", Length = "0x30")]
	[Token(Token = "0x6001653")]
	protected Encoding() { }

	[Address(RVA = "0x115D150", Offset = "0x115D150", Length = "0x88")]
	[Token(Token = "0x6001654")]
	protected Encoding(int codePage) { }

	[Address(RVA = "0x115F174", Offset = "0x115F174", Length = "0x88")]
	[ComVisible(False)]
	[Token(Token = "0x600166A")]
	public override object Clone() { }

	[Address(RVA = "0x116003C", Offset = "0x116003C", Length = "0x60")]
	[Token(Token = "0x6001685")]
	private static Encoding CreateDefaultEncoding() { }

	[Address(RVA = "0x115D30C", Offset = "0x115D30C", Length = "0x3A4")]
	[Token(Token = "0x600165B")]
	internal void DeserializeEncoding(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x11603C0", Offset = "0x11603C0", Length = "0xC8")]
	[Token(Token = "0x6001692")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x115E444", Offset = "0x115E444", Length = "0xA0")]
	[Token(Token = "0x600166C")]
	public static Encoding get_ASCII() { }

	[Address(RVA = "0x115E254", Offset = "0x115E254", Length = "0xA8")]
	[Token(Token = "0x600168E")]
	public static Encoding get_BigEndianUnicode() { }

	[Address(RVA = "0x115FFA0", Offset = "0x115FFA0", Length = "0x8")]
	[Token(Token = "0x6001683")]
	public override int get_CodePage() { }

	[Address(RVA = "0x115F16C", Offset = "0x115F16C", Length = "0x8")]
	[Token(Token = "0x6001668")]
	public DecoderFallback get_DecoderFallback() { }

	[Address(RVA = "0x115E130", Offset = "0x115E130", Length = "0x7C")]
	[Token(Token = "0x6001687")]
	public static Encoding get_Default() { }

	[Address(RVA = "0x115F164", Offset = "0x115F164", Length = "0x8")]
	[Token(Token = "0x6001666")]
	public EncoderFallback get_EncoderFallback() { }

	[Address(RVA = "0x115F128", Offset = "0x115F128", Length = "0xC")]
	[Token(Token = "0x6001664")]
	public override string get_EncodingName() { }

	[Address(RVA = "0x115D858", Offset = "0x115D858", Length = "0x98")]
	[Token(Token = "0x600165D")]
	private static object get_InternalSyncObject() { }

	[Address(RVA = "0x115F1FC", Offset = "0x115F1FC", Length = "0x8")]
	[Token(Token = "0x600166B")]
	public bool get_IsReadOnly() { }

	[Address(RVA = "0x115E4E4", Offset = "0x115E4E4", Length = "0xA0")]
	[Token(Token = "0x600166D")]
	private static Encoding get_Latin1() { }

	[Address(RVA = "0x115EFB4", Offset = "0x115EFB4", Length = "0x54")]
	[Token(Token = "0x6001662")]
	public override ReadOnlySpan<Byte> get_Preamble() { }

	[Address(RVA = "0x115E1AC", Offset = "0x115E1AC", Length = "0xA8")]
	[Token(Token = "0x600168D")]
	public static Encoding get_Unicode() { }

	[Address(RVA = "0x115E39C", Offset = "0x115E39C", Length = "0xA8")]
	[Token(Token = "0x6001691")]
	public static Encoding get_UTF32() { }

	[Address(RVA = "0x115E2FC", Offset = "0x115E2FC", Length = "0xA0")]
	[Token(Token = "0x600168F")]
	public static Encoding get_UTF7() { }

	[Address(RVA = "0x115CF78", Offset = "0x115CF78", Length = "0xA4")]
	[Token(Token = "0x6001690")]
	public static Encoding get_UTF8() { }

	[Address(RVA = "0x115F134", Offset = "0x115F134", Length = "0x30")]
	[Token(Token = "0x6001665")]
	public override string get_WebName() { }

	[Address(RVA = "0x1160538", Offset = "0x1160538", Length = "0x58")]
	[Token(Token = "0x6001695")]
	internal override Char[] GetBestFitBytesToUnicodeData() { }

	[Address(RVA = "0x11604E0", Offset = "0x11604E0", Length = "0x58")]
	[Token(Token = "0x6001694")]
	internal override Char[] GetBestFitUnicodeToBytesData() { }

	[Address(RVA = "0x115F28C", Offset = "0x115F28C", Length = "0x164")]
	[CLSCompliant(False)]
	[ComVisible(False)]
	[Token(Token = "0x6001670")]
	public override int GetByteCount(Char* chars, int count) { }

	[Address(RVA = "0x115F3F0", Offset = "0x115F3F0", Length = "0x10")]
	[Token(Token = "0x6001671")]
	internal override int GetByteCount(Char* chars, int count, EncoderNLS encoder) { }

	[Address(RVA = "0x115F204", Offset = "0x115F204", Length = "0x88")]
	[Token(Token = "0x600166E")]
	public override int GetByteCount(string s) { }

	[Address(RVA = "0x1160860", Offset = "0x1160860", Length = "0x88")]
	[Token(Token = "0x600169A")]
	public override int GetByteCount(ReadOnlySpan<Char> chars) { }

	[Token(Token = "0x600166F")]
	public abstract int GetByteCount(Char[] chars, int index, int count) { }

	[Address(RVA = "0x115F6FC", Offset = "0x115F6FC", Length = "0x210")]
	[CLSCompliant(False)]
	[ComVisible(False)]
	[Token(Token = "0x6001678")]
	public override int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount) { }

	[Address(RVA = "0x115F540", Offset = "0x115F540", Length = "0x100")]
	[Token(Token = "0x6001675")]
	public override Byte[] GetBytes(string s) { }

	[Address(RVA = "0x115F640", Offset = "0x115F640", Length = "0xAC")]
	[Token(Token = "0x6001676")]
	public override int GetBytes(string s, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Token(Token = "0x6001674")]
	public abstract int GetBytes(Char[] chars, int charIndex, int charCount, Byte[] bytes, int byteIndex) { }

	[Address(RVA = "0x115F6EC", Offset = "0x115F6EC", Length = "0x10")]
	[Token(Token = "0x6001677")]
	internal override int GetBytes(Char* chars, int charCount, Byte* bytes, int byteCount, EncoderNLS encoder) { }

	[Address(RVA = "0x115F400", Offset = "0x115F400", Length = "0x88")]
	[Token(Token = "0x6001672")]
	public override Byte[] GetBytes(Char[] chars) { }

	[Address(RVA = "0x115F488", Offset = "0x115F488", Length = "0xB8")]
	[Token(Token = "0x6001673")]
	public override Byte[] GetBytes(Char[] chars, int index, int count) { }

	[Address(RVA = "0x11608E8", Offset = "0x11608E8", Length = "0xD4")]
	[Token(Token = "0x600169B")]
	public override int GetBytes(ReadOnlySpan<Char> chars, Span<Byte> bytes) { }

	[Token(Token = "0x6001679")]
	public abstract int GetCharCount(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x115F90C", Offset = "0x115F90C", Length = "0x170")]
	[CLSCompliant(False)]
	[ComVisible(False)]
	[Token(Token = "0x600167A")]
	public override int GetCharCount(Byte* bytes, int count) { }

	[Address(RVA = "0x115FA7C", Offset = "0x115FA7C", Length = "0x10")]
	[Token(Token = "0x600167B")]
	internal override int GetCharCount(Byte* bytes, int count, DecoderNLS decoder) { }

	[Address(RVA = "0x115FA8C", Offset = "0x115FA8C", Length = "0xBC")]
	[Token(Token = "0x600167C")]
	public override Char[] GetChars(Byte[] bytes, int index, int count) { }

	[Token(Token = "0x600167D")]
	public abstract int GetChars(Byte[] bytes, int byteIndex, int byteCount, Char[] chars, int charIndex) { }

	[Address(RVA = "0x115FB48", Offset = "0x115FB48", Length = "0x214")]
	[CLSCompliant(False)]
	[ComVisible(False)]
	[Token(Token = "0x600167E")]
	public override int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount) { }

	[Address(RVA = "0x115FD5C", Offset = "0x115FD5C", Length = "0x10")]
	[Token(Token = "0x600167F")]
	internal override int GetChars(Byte* bytes, int byteCount, Char* chars, int charCount, DecoderNLS decoder) { }

	[Address(RVA = "0x115FE50", Offset = "0x115FE50", Length = "0xD4")]
	[Token(Token = "0x6001681")]
	public override int GetChars(ReadOnlySpan<Byte> bytes, Span<Char> chars) { }

	[Address(RVA = "0x115F008", Offset = "0x115F008", Length = "0x120")]
	[Token(Token = "0x6001663")]
	private void GetDataItem() { }

	[Address(RVA = "0x115FFA8", Offset = "0x115FFA8", Length = "0x64")]
	[Token(Token = "0x6001684")]
	public override Decoder GetDecoder() { }

	[Address(RVA = "0x116027C", Offset = "0x116027C", Length = "0x64")]
	[Token(Token = "0x6001688")]
	public override Encoder GetEncoder() { }

	[Address(RVA = "0x115EEC0", Offset = "0x115EEC0", Length = "0x9C")]
	[Token(Token = "0x6001660")]
	public static Encoding GetEncoding(string name) { }

	[Address(RVA = "0x115D8F0", Offset = "0x115D8F0", Length = "0x840")]
	[Token(Token = "0x600165E")]
	public static Encoding GetEncoding(int codepage) { }

	[Address(RVA = "0x115EC44", Offset = "0x115EC44", Length = "0x104")]
	[Token(Token = "0x600165F")]
	public static Encoding GetEncoding(int codepage, EncoderFallback encoderFallback, DecoderFallback decoderFallback) { }

	[Address(RVA = "0x1160488", Offset = "0x1160488", Length = "0x58")]
	[Token(Token = "0x6001693")]
	public virtual int GetHashCode() { }

	[Token(Token = "0x6001689")]
	public abstract int GetMaxByteCount(int charCount) { }

	[Token(Token = "0x600168A")]
	public abstract int GetMaxCharCount(int byteCount) { }

	[Address(RVA = "0x115EF5C", Offset = "0x115EF5C", Length = "0x58")]
	[Token(Token = "0x6001661")]
	public override Byte[] GetPreamble() { }

	[Address(RVA = "0x1160310", Offset = "0x1160310", Length = "0x88")]
	[Token(Token = "0x600168B")]
	public override string GetString(Byte[] bytes) { }

	[Address(RVA = "0x1160398", Offset = "0x1160398", Length = "0x28")]
	[Token(Token = "0x600168C")]
	public override string GetString(Byte[] bytes, int index, int count) { }

	[Address(RVA = "0x115FD6C", Offset = "0x115FD6C", Length = "0xE4")]
	[CLSCompliant(False)]
	[ComVisible(False)]
	[Token(Token = "0x6001680")]
	public string GetString(Byte* bytes, int byteCount) { }

	[Address(RVA = "0x115FF24", Offset = "0x115FF24", Length = "0x7C")]
	[Token(Token = "0x6001682")]
	public string GetString(ReadOnlySpan<Byte> bytes) { }

	[Address(RVA = "0x115D27C", Offset = "0x115D27C", Length = "0x3C")]
	[Token(Token = "0x6001657")]
	internal void OnDeserialized() { }

	[Address(RVA = "0x115D2C8", Offset = "0x115D2C8", Length = "0x3C")]
	[OnDeserialized]
	[Token(Token = "0x6001659")]
	private void OnDeserialized(StreamingContext ctx) { }

	[Address(RVA = "0x115D26C", Offset = "0x115D26C", Length = "0x10")]
	[Token(Token = "0x6001656")]
	internal void OnDeserializing() { }

	[Address(RVA = "0x115D2B8", Offset = "0x115D2B8", Length = "0x10")]
	[OnDeserializing]
	[Token(Token = "0x6001658")]
	private void OnDeserializing(StreamingContext ctx) { }

	[Address(RVA = "0x115D304", Offset = "0x115D304", Length = "0x8")]
	[OnSerializing]
	[Token(Token = "0x600165A")]
	private void OnSerializing(StreamingContext ctx) { }

	[Address(RVA = "0x115D6B0", Offset = "0x115D6B0", Length = "0x1A8")]
	[Token(Token = "0x600165C")]
	internal void SerializeEncoding(SerializationInfo info, StreamingContext context) { }

	[Address(RVA = "0x115EE04", Offset = "0x115EE04", Length = "0xBC")]
	[Token(Token = "0x6001669")]
	public void set_DecoderFallback(DecoderFallback value) { }

	[Address(RVA = "0x115ED48", Offset = "0x115ED48", Length = "0xBC")]
	[Token(Token = "0x6001667")]
	public void set_EncoderFallback(EncoderFallback value) { }

	[Address(RVA = "0x115D1D8", Offset = "0x115D1D8", Length = "0x94")]
	[Token(Token = "0x6001655")]
	internal override void SetDefaultFallbacks() { }

	[Address(RVA = "0x1160274", Offset = "0x1160274", Length = "0x8")]
	[Token(Token = "0x6001686")]
	internal void setReadOnly(bool value = true) { }

	[Address(RVA = "0x1160590", Offset = "0x1160590", Length = "0xFC")]
	[Token(Token = "0x6001696")]
	internal void ThrowBytesOverflow() { }

	[Address(RVA = "0x116068C", Offset = "0x116068C", Length = "0x6C")]
	[Token(Token = "0x6001697")]
	internal void ThrowBytesOverflow(EncoderNLS encoder, bool nothingEncoded) { }

	[Address(RVA = "0x11606F8", Offset = "0x11606F8", Length = "0xFC")]
	[Token(Token = "0x6001698")]
	internal void ThrowCharsOverflow() { }

	[Address(RVA = "0x11607F4", Offset = "0x11607F4", Length = "0x6C")]
	[Token(Token = "0x6001699")]
	internal void ThrowCharsOverflow(DecoderNLS decoder, bool nothingDecoded) { }

}

