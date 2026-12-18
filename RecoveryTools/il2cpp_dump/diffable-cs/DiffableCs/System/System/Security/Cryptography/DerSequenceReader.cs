namespace System.Security.Cryptography;

[Token(Token = "0x20000C6")]
internal class DerSequenceReader
{
	[CompilerGenerated]
	[Token(Token = "0x20000C8")]
	private sealed class <>c
	{
		[Token(Token = "0x40003A7")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40003A8")]
		public static Func<Encoding> <>9__45_0; //Field offset: 0x8
		[Token(Token = "0x40003A9")]
		public static Func<Encoding> <>9__45_1; //Field offset: 0x10
		[Token(Token = "0x40003AA")]
		public static Func<DateTimeFormatInfo> <>9__51_0; //Field offset: 0x18

		[Address(RVA = "0x1700AB8", Offset = "0x1700AB8", Length = "0x5C")]
		[Token(Token = "0x60004AC")]
		private static <>c() { }

		[Address(RVA = "0x1700B14", Offset = "0x1700B14", Length = "0x8")]
		[Token(Token = "0x60004AD")]
		public <>c() { }

		[Address(RVA = "0x1700B1C", Offset = "0x1700B1C", Length = "0x5C")]
		[Token(Token = "0x60004AE")]
		internal Encoding <ReadT61String>b__45_0() { }

		[Address(RVA = "0x1700B78", Offset = "0x1700B78", Length = "0x44")]
		[Token(Token = "0x60004AF")]
		internal Encoding <ReadT61String>b__45_1() { }

		[Address(RVA = "0x1700BBC", Offset = "0x1700BBC", Length = "0xCC")]
		[Token(Token = "0x60004B0")]
		internal DateTimeFormatInfo <ReadTime>b__51_0() { }

	}

	[Token(Token = "0x20000C7")]
	public enum DerTag
	{
		Boolean = 1,
		Integer = 2,
		BitString = 3,
		OctetString = 4,
		Null = 5,
		ObjectIdentifier = 6,
		UTF8String = 12,
		Sequence = 16,
		Set = 17,
		PrintableString = 19,
		T61String = 20,
		IA5String = 22,
		UTCTime = 23,
		GeneralizedTime = 24,
		BMPString = 30,
	}

	[Token(Token = "0x4000390")]
	internal static DateTimeFormatInfo s_validityDateTimeFormatInfo; //Field offset: 0x0
	[Token(Token = "0x4000391")]
	private static Encoding s_utf8EncodingWithExceptionFallback; //Field offset: 0x8
	[Token(Token = "0x4000392")]
	private static Encoding s_latin1Encoding; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000393")]
	private readonly Byte[] _data; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000394")]
	private readonly int _end; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000395")]
	private int _position; //Field offset: 0x1C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000396")]
	private int <ContentLength>k__BackingField; //Field offset: 0x20

	[Token(Token = "0x170000BE")]
	private int ContentLength
	{
		[Address(RVA = "0x16FF5A0", Offset = "0x16FF5A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600048C")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170000BF")]
	internal bool HasData
	{
		[Address(RVA = "0x16FF788", Offset = "0x16FF788", Length = "0x10")]
		[Token(Token = "0x6000490")]
		internal get { } //Length: 16
	}

	[Address(RVA = "0x16FF5A8", Offset = "0x16FF5A8", Length = "0x20")]
	[Token(Token = "0x600048D")]
	internal DerSequenceReader(Byte[] data) { }

	[Address(RVA = "0x16FF5C8", Offset = "0x16FF5C8", Length = "0x14")]
	[Token(Token = "0x600048E")]
	internal DerSequenceReader(Byte[] data, int offset, int length) { }

	[Address(RVA = "0x16FF5DC", Offset = "0x16FF5DC", Length = "0xF0")]
	[Token(Token = "0x600048F")]
	private DerSequenceReader(DerTag tagToEat, Byte[] data, int offset, int length) { }

	[Address(RVA = "0x1700278", Offset = "0x1700278", Length = "0x98")]
	[Token(Token = "0x60004A9")]
	private static void CheckTag(DerTag expected, Byte[] data, int position) { }

	[Address(RVA = "0x16FF74C", Offset = "0x16FF74C", Length = "0x3C")]
	[Token(Token = "0x60004AA")]
	private int EatLength() { }

	[Address(RVA = "0x16FF6CC", Offset = "0x16FF6CC", Length = "0x80")]
	[Token(Token = "0x60004A8")]
	private void EatTag(DerTag expected) { }

	[Address(RVA = "0x16FF788", Offset = "0x16FF788", Length = "0x10")]
	[Token(Token = "0x6000490")]
	internal bool get_HasData() { }

	[Address(RVA = "0x16FF798", Offset = "0x16FF798", Length = "0x94")]
	[Token(Token = "0x6000491")]
	internal byte PeekTag() { }

	[Address(RVA = "0x16FFC9C", Offset = "0x16FFC9C", Length = "0x144")]
	[Token(Token = "0x6000497")]
	internal Byte[] ReadBitString() { }

	[Address(RVA = "0x1700A38", Offset = "0x1700A38", Length = "0x80")]
	[Token(Token = "0x60004A4")]
	internal string ReadBMPString() { }

	[Address(RVA = "0x16FFA54", Offset = "0x16FFA54", Length = "0xC8")]
	[Token(Token = "0x6000494")]
	internal bool ReadBoolean() { }

	[Address(RVA = "0x17001B8", Offset = "0x17001B8", Length = "0xC0")]
	[Token(Token = "0x600049B")]
	private DerSequenceReader ReadCollectionWithTag(DerTag expected) { }

	[Address(RVA = "0x16FFBEC", Offset = "0x16FFBEC", Length = "0xB0")]
	[Token(Token = "0x60004A7")]
	private Byte[] ReadContentAsBytes() { }

	[Address(RVA = "0x17007B4", Offset = "0x17007B4", Length = "0x4C")]
	[Token(Token = "0x60004A3")]
	internal DateTime ReadGeneralizedTime() { }

	[Address(RVA = "0x17003A0", Offset = "0x17003A0", Length = "0x80")]
	[Token(Token = "0x600049F")]
	internal string ReadIA5String() { }

	[Address(RVA = "0x16FFB1C", Offset = "0x16FFB1C", Length = "0xB4")]
	[Token(Token = "0x6000495")]
	internal int ReadInteger() { }

	[Address(RVA = "0x16FFBD0", Offset = "0x16FFBD0", Length = "0x1C")]
	[Token(Token = "0x6000496")]
	internal Byte[] ReadIntegerBytes() { }

	[Address(RVA = "0x16FF880", Offset = "0x16FF880", Length = "0xB4")]
	[Token(Token = "0x6000493")]
	internal Byte[] ReadNextEncodedValue() { }

	[Address(RVA = "0x16FFDE0", Offset = "0x16FFDE0", Length = "0x1C")]
	[Token(Token = "0x6000498")]
	internal Byte[] ReadOctetString() { }

	[Address(RVA = "0x16FFDFC", Offset = "0x16FFDFC", Length = "0x2C0")]
	[Token(Token = "0x6000499")]
	internal string ReadOidAsString() { }

	[Address(RVA = "0x1700320", Offset = "0x1700320", Length = "0x80")]
	[Token(Token = "0x600049E")]
	internal string ReadPrintableString() { }

	[Address(RVA = "0x1700310", Offset = "0x1700310", Length = "0x8")]
	[Token(Token = "0x600049C")]
	internal DerSequenceReader ReadSequence() { }

	[Address(RVA = "0x1700318", Offset = "0x1700318", Length = "0x8")]
	[Token(Token = "0x600049D")]
	internal DerSequenceReader ReadSet() { }

	[Address(RVA = "0x1700420", Offset = "0x1700420", Length = "0x2C8")]
	[Token(Token = "0x60004A0")]
	internal string ReadT61String() { }

	[Address(RVA = "0x1700800", Offset = "0x1700800", Length = "0x238")]
	[Token(Token = "0x60004A6")]
	private DateTime ReadTime(DerTag timeTag, string formatString) { }

	[Address(RVA = "0x1700768", Offset = "0x1700768", Length = "0x4C")]
	[Token(Token = "0x60004A2")]
	internal DateTime ReadUtcTime() { }

	[Address(RVA = "0x17000BC", Offset = "0x17000BC", Length = "0x80")]
	[Token(Token = "0x600049A")]
	internal string ReadUtf8String() { }

	[Address(RVA = "0x17006E8", Offset = "0x17006E8", Length = "0x80")]
	[Token(Token = "0x60004A1")]
	internal DateTime ReadX509Date() { }

	[Address(RVA = "0x16FF934", Offset = "0x16FF934", Length = "0x120")]
	[Token(Token = "0x60004AB")]
	private static int ScanContentLength(Byte[] data, int offset, int end, out int bytesConsumed) { }

	[Address(RVA = "0x16FF5A0", Offset = "0x16FF5A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600048C")]
	private void set_ContentLength(int value) { }

	[Address(RVA = "0x16FF82C", Offset = "0x16FF82C", Length = "0x54")]
	[Token(Token = "0x6000492")]
	internal void SkipValue() { }

	[Address(RVA = "0x170013C", Offset = "0x170013C", Length = "0x7C")]
	[Token(Token = "0x60004A5")]
	private static string TrimTrailingNulls(string value) { }

}

