namespace System;

[NonVersionable]
[Token(Token = "0x20000C3")]
public struct Guid : IFormattable, IComparable, IComparable<Guid>, IEquatable<Guid>, ISpanFormattable
{
	[Token(Token = "0x20000C5")]
	private enum GuidParseThrowStyle
	{
		None = 0,
		All = 1,
		AllButOverflow = 2,
	}

	[Token(Token = "0x20000C7")]
	private struct GuidResult
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000340")]
		internal Guid _parsedGuid; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000341")]
		internal GuidParseThrowStyle _throwStyle; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000342")]
		private ParseFailureKind _failure; //Field offset: 0x14
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000343")]
		private string _failureMessageID; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000344")]
		private object _failureMessageFormatArgument; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000345")]
		private string _failureArgumentName; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000346")]
		private Exception _innerException; //Field offset: 0x30

		[Address(RVA = "0x128FB4C", Offset = "0x128FB4C", Length = "0x184")]
		[Token(Token = "0x6000731")]
		internal Exception GetGuidParseException() { }

		[Address(RVA = "0x1292300", Offset = "0x1292300", Length = "0x8")]
		[Token(Token = "0x600072C")]
		internal void Init(GuidParseThrowStyle canThrow) { }

		[Address(RVA = "0x129158C", Offset = "0x129158C", Length = "0x10")]
		[Token(Token = "0x600072D")]
		internal void SetFailure(Exception nativeException) { }

		[Address(RVA = "0x12900BC", Offset = "0x12900BC", Length = "0x10")]
		[Token(Token = "0x600072E")]
		internal void SetFailure(ParseFailureKind failure, string failureMessageID) { }

		[Address(RVA = "0x129119C", Offset = "0x129119C", Length = "0xC")]
		[Token(Token = "0x600072F")]
		internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument) { }

		[Address(RVA = "0x1290DF0", Offset = "0x1290DF0", Length = "0x3C")]
		[Token(Token = "0x6000730")]
		internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument, string failureArgumentName, Exception innerException) { }

	}

	[Flags]
	[Token(Token = "0x20000C4")]
	private enum GuidStyles
	{
		None = 0,
		AllowParenthesis = 1,
		AllowBraces = 2,
		AllowDashes = 4,
		AllowHexPrefix = 8,
		RequireParenthesis = 16,
		RequireBraces = 32,
		RequireDashes = 64,
		RequireHexPrefix = 128,
		HexFormat = 160,
		NumberFormat = 0,
		DigitFormat = 64,
		BraceFormat = 96,
		ParenthesisFormat = 80,
		Any = 15,
	}

	[Token(Token = "0x20000C6")]
	private enum ParseFailureKind
	{
		None = 0,
		ArgumentNull = 1,
		Format = 2,
		FormatWithParameter = 3,
		NativeException = 4,
		FormatWithInnerException = 5,
	}

	[Token(Token = "0x4000319")]
	public static readonly Guid Empty; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400031A")]
	private int _a; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x400031B")]
	private short _b; //Field offset: 0x4
	[FieldOffset(Offset = "0x6")]
	[Token(Token = "0x400031C")]
	private short _c; //Field offset: 0x6
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400031D")]
	private byte _d; //Field offset: 0x8
	[FieldOffset(Offset = "0x9")]
	[Token(Token = "0x400031E")]
	private byte _e; //Field offset: 0x9
	[FieldOffset(Offset = "0xA")]
	[Token(Token = "0x400031F")]
	private byte _f; //Field offset: 0xA
	[FieldOffset(Offset = "0xB")]
	[Token(Token = "0x4000320")]
	private byte _g; //Field offset: 0xB
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000321")]
	private byte _h; //Field offset: 0xC
	[FieldOffset(Offset = "0xD")]
	[Token(Token = "0x4000322")]
	private byte _i; //Field offset: 0xD
	[FieldOffset(Offset = "0xE")]
	[Token(Token = "0x4000323")]
	private byte _j; //Field offset: 0xE
	[FieldOffset(Offset = "0xF")]
	[Token(Token = "0x4000324")]
	private byte _k; //Field offset: 0xF

	[Address(RVA = "0x128F5E0", Offset = "0x128F5E0", Length = "0x94")]
	[Token(Token = "0x6000706")]
	public Guid(Byte[] b) { }

	[Address(RVA = "0x128F674", Offset = "0x128F674", Length = "0x124")]
	[Token(Token = "0x6000707")]
	public Guid(ReadOnlySpan<Byte> b) { }

	[Address(RVA = "0x128F798", Offset = "0x128F798", Length = "0x40")]
	[Token(Token = "0x6000708")]
	public Guid(int a, short b, short c, byte d, byte e, byte f, byte g, byte h, byte i, byte j, byte k) { }

	[Address(RVA = "0x128F7D8", Offset = "0x128F7D8", Length = "0xF0")]
	[Token(Token = "0x6000709")]
	public Guid(string g) { }

	[Address(RVA = "0x1291CAC", Offset = "0x1291CAC", Length = "0xD0")]
	[Token(Token = "0x6000723")]
	public override int CompareTo(Guid value) { }

	[Address(RVA = "0x1291B1C", Offset = "0x1291B1C", Length = "0x190")]
	[Token(Token = "0x6000722")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x1290E2C", Offset = "0x1290E2C", Length = "0x2B0")]
	[Token(Token = "0x6000719")]
	private static ReadOnlySpan<Char> EatAllWhitespace(ReadOnlySpan<Char> str) { }

	[Address(RVA = "0x1291A20", Offset = "0x1291A20", Length = "0xA8")]
	[Token(Token = "0x600071F")]
	public virtual bool Equals(object o) { }

	[Address(RVA = "0x1291AC8", Offset = "0x1291AC8", Length = "0x44")]
	[Token(Token = "0x6000720")]
	public override bool Equals(Guid g) { }

	[Address(RVA = "0x1291A04", Offset = "0x1291A04", Length = "0x1C")]
	[Token(Token = "0x600071E")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1291B0C", Offset = "0x1291B0C", Length = "0x10")]
	[Token(Token = "0x6000721")]
	private int GetResult(uint me, uint them) { }

	[Address(RVA = "0x1291DC4", Offset = "0x1291DC4", Length = "0x7C")]
	[Token(Token = "0x6000727")]
	private static int HexsToChars(Char* guidChars, int a, int b) { }

	[Address(RVA = "0x1291E40", Offset = "0x1291E40", Length = "0x9C")]
	[Token(Token = "0x6000728")]
	private static int HexsToCharsHexOutput(Char* guidChars, int a, int b) { }

	[Address(RVA = "0x1291DA8", Offset = "0x1291DA8", Length = "0x1C")]
	[Token(Token = "0x6000726")]
	private static char HexToChar(int a) { }

	[Address(RVA = "0x12910DC", Offset = "0x12910DC", Length = "0xC0")]
	[Token(Token = "0x600071A")]
	private static bool IsHexPrefix(ReadOnlySpan<Char> str, int i) { }

	[Address(RVA = "0x128F594", Offset = "0x128F594", Length = "0x4C")]
	[Token(Token = "0x6000705")]
	public static Guid NewGuid() { }

	[Address(RVA = "0x1291D7C", Offset = "0x1291D7C", Length = "0x28")]
	[Token(Token = "0x6000724")]
	public static bool op_Equality(Guid a, Guid b) { }

	[Address(RVA = "0x128FCD0", Offset = "0x128FCD0", Length = "0x94")]
	[Token(Token = "0x600070A")]
	public static Guid Parse(string input) { }

	[Address(RVA = "0x128FD64", Offset = "0x128FD64", Length = "0x64")]
	[Token(Token = "0x600070B")]
	public static Guid Parse(ReadOnlySpan<Char> input) { }

	[Address(RVA = "0x12911A8", Offset = "0x12911A8", Length = "0x2C")]
	[Token(Token = "0x6000716")]
	private static bool StringToInt(ReadOnlySpan<Char> str, int requiredLength, int flags, out int result, ref GuidResult parseResult) { }

	[Address(RVA = "0x1291368", Offset = "0x1291368", Length = "0x1F0")]
	[Token(Token = "0x6000717")]
	private static bool StringToInt(ReadOnlySpan<Char> str, ref int parsePos, int requiredLength, int flags, out int result, ref GuidResult parseResult) { }

	[Address(RVA = "0x1291218", Offset = "0x1291218", Length = "0x150")]
	[Token(Token = "0x6000718")]
	private static bool StringToLong(ReadOnlySpan<Char> str, ref int parsePos, int flags, out long result, ref GuidResult parseResult) { }

	[Address(RVA = "0x1291558", Offset = "0x1291558", Length = "0x34")]
	[Token(Token = "0x6000715")]
	private static bool StringToShort(ReadOnlySpan<Char> str, ref int parsePos, int requiredLength, int flags, out short result, ref GuidResult parseResult) { }

	[Address(RVA = "0x12911D4", Offset = "0x12911D4", Length = "0x44")]
	[Token(Token = "0x6000714")]
	private static bool StringToShort(ReadOnlySpan<Char> str, int requiredLength, int flags, out short result, ref GuidResult parseResult) { }

	[Address(RVA = "0x12922FC", Offset = "0x12922FC", Length = "0x4")]
	[Token(Token = "0x600072B")]
	private override bool System.ISpanFormattable.TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format, IFormatProvider provider) { }

	[Address(RVA = "0x12916AC", Offset = "0x12916AC", Length = "0x94")]
	[Token(Token = "0x600071C")]
	public Byte[] ToByteArray() { }

	[Address(RVA = "0x1291740", Offset = "0x1291740", Length = "0x48")]
	[Token(Token = "0x600071D")]
	public virtual string ToString() { }

	[Address(RVA = "0x1291788", Offset = "0x1291788", Length = "0x27C")]
	[Token(Token = "0x6000729")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x1291DA4", Offset = "0x1291DA4", Length = "0x4")]
	[Token(Token = "0x6000725")]
	public string ToString(string format) { }

	[Address(RVA = "0x1291EDC", Offset = "0x1291EDC", Length = "0x420")]
	[Token(Token = "0x600072A")]
	public bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null) { }

	[Address(RVA = "0x128FDC8", Offset = "0x128FDC8", Length = "0x8C")]
	[Token(Token = "0x600070C")]
	public static bool TryParse(string input, out Guid result) { }

	[Address(RVA = "0x128FE54", Offset = "0x128FE54", Length = "0x4C")]
	[Token(Token = "0x600070D")]
	public static bool TryParse(ReadOnlySpan<Char> input, out Guid result) { }

	[Address(RVA = "0x128FF64", Offset = "0x128FF64", Length = "0x148")]
	[Token(Token = "0x600070F")]
	public static bool TryParseExact(ReadOnlySpan<Char> input, ReadOnlySpan<Char> format, out Guid result) { }

	[Address(RVA = "0x128FEA0", Offset = "0x128FEA0", Length = "0xC4")]
	[Token(Token = "0x600070E")]
	public static bool TryParseExact(string input, string format, out Guid result) { }

	[Address(RVA = "0x128F8C8", Offset = "0x128F8C8", Length = "0x284")]
	[Token(Token = "0x6000710")]
	private static bool TryParseGuid(ReadOnlySpan<Char> guidString, GuidStyles flags, ref GuidResult result) { }

	[Address(RVA = "0x12900CC", Offset = "0x12900CC", Length = "0x28C")]
	[Token(Token = "0x6000713")]
	private static bool TryParseGuidWithDashes(ReadOnlySpan<Char> guidString, ref GuidResult result) { }

	[Address(RVA = "0x1290358", Offset = "0x1290358", Length = "0x700")]
	[Token(Token = "0x6000711")]
	private static bool TryParseGuidWithHexPrefix(ReadOnlySpan<Char> guidString, ref GuidResult result) { }

	[Address(RVA = "0x1290A58", Offset = "0x1290A58", Length = "0x398")]
	[Token(Token = "0x6000712")]
	private static bool TryParseGuidWithNoStyle(ReadOnlySpan<Char> guidString, ref GuidResult result) { }

	[Address(RVA = "0x129159C", Offset = "0x129159C", Length = "0x110")]
	[Token(Token = "0x600071B")]
	private void WriteByteHelper(Span<Byte> destination) { }

}

