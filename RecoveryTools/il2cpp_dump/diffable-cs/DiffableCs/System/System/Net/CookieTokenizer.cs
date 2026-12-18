namespace System.Net;

[Token(Token = "0x2000220")]
internal class CookieTokenizer
{
	[Token(Token = "0x2000221")]
	private struct RecognizedAttribute
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008A0")]
		private string m_name; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008A1")]
		private CookieToken m_token; //Field offset: 0x8

		[Token(Token = "0x1700030B")]
		internal CookieToken Token
		{
			[Address(RVA = "0x176BA78", Offset = "0x176BA78", Length = "0x8")]
			[Token(Token = "0x6000E16")]
			internal get { } //Length: 8
		}

		[Address(RVA = "0x176BA6C", Offset = "0x176BA6C", Length = "0xC")]
		[Token(Token = "0x6000E15")]
		internal RecognizedAttribute(string name, CookieToken token) { }

		[Address(RVA = "0x176BA78", Offset = "0x176BA78", Length = "0x8")]
		[Token(Token = "0x6000E16")]
		internal CookieToken get_Token() { }

		[Address(RVA = "0x176B738", Offset = "0x176B738", Length = "0x24")]
		[Token(Token = "0x6000E17")]
		internal bool IsEqualTo(string value) { }

	}

	[Token(Token = "0x400089E")]
	private static RecognizedAttribute[] RecognizedAttributes; //Field offset: 0x0
	[Token(Token = "0x400089F")]
	private static RecognizedAttribute[] RecognizedServerAttributes; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000894")]
	private bool m_eofCookie; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000895")]
	private int m_index; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000896")]
	private int m_length; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000897")]
	private string m_name; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000898")]
	private bool m_quoted; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000899")]
	private int m_start; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400089A")]
	private CookieToken m_token; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400089B")]
	private int m_tokenLength; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400089C")]
	private string m_tokenStream; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400089D")]
	private string m_value; //Field offset: 0x40

	[Token(Token = "0x17000305")]
	internal bool EndOfCookie
	{
		[Address(RVA = "0x176B0F4", Offset = "0x176B0F4", Length = "0x8")]
		[Token(Token = "0x6000E04")]
		internal get { } //Length: 8
		[Address(RVA = "0x176B0FC", Offset = "0x176B0FC", Length = "0x8")]
		[Token(Token = "0x6000E05")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000306")]
	internal bool Eof
	{
		[Address(RVA = "0x176B104", Offset = "0x176B104", Length = "0x10")]
		[Token(Token = "0x6000E06")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x17000307")]
	internal string Name
	{
		[Address(RVA = "0x176B114", Offset = "0x176B114", Length = "0x8")]
		[Token(Token = "0x6000E07")]
		internal get { } //Length: 8
		[Address(RVA = "0x176B11C", Offset = "0x176B11C", Length = "0x8")]
		[Token(Token = "0x6000E08")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000308")]
	internal bool Quoted
	{
		[Address(RVA = "0x176B124", Offset = "0x176B124", Length = "0x8")]
		[Token(Token = "0x6000E09")]
		internal get { } //Length: 8
		[Address(RVA = "0x176B12C", Offset = "0x176B12C", Length = "0x8")]
		[Token(Token = "0x6000E0A")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000309")]
	internal CookieToken Token
	{
		[Address(RVA = "0x176B134", Offset = "0x176B134", Length = "0x8")]
		[Token(Token = "0x6000E0B")]
		internal get { } //Length: 8
		[Address(RVA = "0x176B13C", Offset = "0x176B13C", Length = "0x8")]
		[Token(Token = "0x6000E0C")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700030A")]
	internal string Value
	{
		[Address(RVA = "0x176B144", Offset = "0x176B144", Length = "0x8")]
		[Token(Token = "0x6000E0D")]
		internal get { } //Length: 8
		[Address(RVA = "0x176B14C", Offset = "0x176B14C", Length = "0x8")]
		[Token(Token = "0x6000E0E")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x176B75C", Offset = "0x176B75C", Length = "0x310")]
	[Token(Token = "0x6000E14")]
	private static CookieTokenizer() { }

	[Address(RVA = "0x176B0BC", Offset = "0x176B0BC", Length = "0x38")]
	[Token(Token = "0x6000E03")]
	internal CookieTokenizer(string tokenStream) { }

	[Address(RVA = "0x176B154", Offset = "0x176B154", Length = "0x5C")]
	[Token(Token = "0x6000E0F")]
	internal string Extract() { }

	[Address(RVA = "0x176B1B0", Offset = "0x176B1B0", Length = "0x26C")]
	[Token(Token = "0x6000E10")]
	internal CookieToken FindNext(bool ignoreComma, bool ignoreEquals) { }

	[Address(RVA = "0x176B0F4", Offset = "0x176B0F4", Length = "0x8")]
	[Token(Token = "0x6000E04")]
	internal bool get_EndOfCookie() { }

	[Address(RVA = "0x176B104", Offset = "0x176B104", Length = "0x10")]
	[Token(Token = "0x6000E06")]
	internal bool get_Eof() { }

	[Address(RVA = "0x176B114", Offset = "0x176B114", Length = "0x8")]
	[Token(Token = "0x6000E07")]
	internal string get_Name() { }

	[Address(RVA = "0x176B124", Offset = "0x176B124", Length = "0x8")]
	[Token(Token = "0x6000E09")]
	internal bool get_Quoted() { }

	[Address(RVA = "0x176B134", Offset = "0x176B134", Length = "0x8")]
	[Token(Token = "0x6000E0B")]
	internal CookieToken get_Token() { }

	[Address(RVA = "0x176B144", Offset = "0x176B144", Length = "0x8")]
	[Token(Token = "0x6000E0D")]
	internal string get_Value() { }

	[Address(RVA = "0x176B41C", Offset = "0x176B41C", Length = "0x134")]
	[Token(Token = "0x6000E11")]
	internal CookieToken Next(bool first, bool parseResponseCookies) { }

	[Address(RVA = "0x176B550", Offset = "0x176B550", Length = "0x34")]
	[Token(Token = "0x6000E12")]
	internal void Reset() { }

	[Address(RVA = "0x176B0FC", Offset = "0x176B0FC", Length = "0x8")]
	[Token(Token = "0x6000E05")]
	internal void set_EndOfCookie(bool value) { }

	[Address(RVA = "0x176B11C", Offset = "0x176B11C", Length = "0x8")]
	[Token(Token = "0x6000E08")]
	internal void set_Name(string value) { }

	[Address(RVA = "0x176B12C", Offset = "0x176B12C", Length = "0x8")]
	[Token(Token = "0x6000E0A")]
	internal void set_Quoted(bool value) { }

	[Address(RVA = "0x176B13C", Offset = "0x176B13C", Length = "0x8")]
	[Token(Token = "0x6000E0C")]
	internal void set_Token(CookieToken value) { }

	[Address(RVA = "0x176B14C", Offset = "0x176B14C", Length = "0x8")]
	[Token(Token = "0x6000E0E")]
	internal void set_Value(string value) { }

	[Address(RVA = "0x176B584", Offset = "0x176B584", Length = "0x1B4")]
	[Token(Token = "0x6000E13")]
	internal CookieToken TokenFromName(bool parseResponseCookies) { }

}

