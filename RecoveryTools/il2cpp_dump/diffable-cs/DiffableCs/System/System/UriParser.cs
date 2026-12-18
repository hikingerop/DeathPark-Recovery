namespace System;

[Token(Token = "0x2000087")]
public abstract class UriParser
{
	[Token(Token = "0x2000089")]
	private class BuiltInUriParser : UriParser
	{

		[Address(RVA = "0x16DC7A4", Offset = "0x16DC7A4", Length = "0x88")]
		[Token(Token = "0x6000262")]
		internal BuiltInUriParser(string lwrCaseScheme, int defaultPort, UriSyntaxFlags syntaxFlags) { }

	}

	[Token(Token = "0x2000088")]
	private enum UriQuirksVersion
	{
		V2 = 2,
		V3 = 3,
	}

	[Token(Token = "0x4000217")]
	private static readonly Dictionary<String, UriParser> m_Table; //Field offset: 0x0
	[Token(Token = "0x4000218")]
	private static Dictionary<String, UriParser> m_TempTable; //Field offset: 0x8
	[Token(Token = "0x400021E")]
	internal static UriParser HttpUri; //Field offset: 0x10
	[Token(Token = "0x400021F")]
	internal static UriParser HttpsUri; //Field offset: 0x18
	[Token(Token = "0x4000220")]
	internal static UriParser WsUri; //Field offset: 0x20
	[Token(Token = "0x4000221")]
	internal static UriParser WssUri; //Field offset: 0x28
	[Token(Token = "0x4000222")]
	internal static UriParser FtpUri; //Field offset: 0x30
	[Token(Token = "0x4000223")]
	internal static UriParser FileUri; //Field offset: 0x38
	[Token(Token = "0x4000224")]
	internal static UriParser GopherUri; //Field offset: 0x40
	[Token(Token = "0x4000225")]
	internal static UriParser NntpUri; //Field offset: 0x48
	[Token(Token = "0x4000226")]
	internal static UriParser NewsUri; //Field offset: 0x50
	[Token(Token = "0x4000227")]
	internal static UriParser MailToUri; //Field offset: 0x58
	[Token(Token = "0x4000228")]
	internal static UriParser UuidUri; //Field offset: 0x60
	[Token(Token = "0x4000229")]
	internal static UriParser TelnetUri; //Field offset: 0x68
	[Token(Token = "0x400022A")]
	internal static UriParser LdapUri; //Field offset: 0x70
	[Token(Token = "0x400022B")]
	internal static UriParser NetTcpUri; //Field offset: 0x78
	[Token(Token = "0x400022C")]
	internal static UriParser NetPipeUri; //Field offset: 0x80
	[Token(Token = "0x400022D")]
	internal static UriParser VsMacrosUri; //Field offset: 0x88
	[Token(Token = "0x400022E")]
	private static readonly UriQuirksVersion s_QuirksVersion; //Field offset: 0x90
	[Token(Token = "0x400022F")]
	private static readonly UriSyntaxFlags HttpSyntaxFlags; //Field offset: 0x94
	[Token(Token = "0x4000230")]
	private static readonly UriSyntaxFlags FileSyntaxFlags; //Field offset: 0x98
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000219")]
	private UriSyntaxFlags m_Flags; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400021A")]
	private UriSyntaxFlags m_UpdatableFlags; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400021B")]
	private bool m_UpdatableFlagsUsed; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x400021C")]
	private int m_Port; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400021D")]
	private string m_Scheme; //Field offset: 0x20

	[Token(Token = "0x1700007B")]
	internal int DefaultPort
	{
		[Address(RVA = "0x16DBBC8", Offset = "0x16DBBC8", Length = "0x8")]
		[Token(Token = "0x600024A")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700007D")]
	internal UriSyntaxFlags Flags
	{
		[Address(RVA = "0x16DC82C", Offset = "0x16DC82C", Length = "0x8")]
		[Token(Token = "0x6000253")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700007E")]
	internal bool IsSimple
	{
		[Address(RVA = "0x16DCBAC", Offset = "0x16DCBAC", Length = "0xC")]
		[Token(Token = "0x600025B")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x1700007A")]
	internal string SchemeName
	{
		[Address(RVA = "0x16DBBC0", Offset = "0x16DBBC0", Length = "0x8")]
		[Token(Token = "0x6000249")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700007C")]
	internal static bool ShouldUseLegacyV2Quirks
	{
		[Address(RVA = "0x16DBA30", Offset = "0x16DBA30", Length = "0x60")]
		[Token(Token = "0x6000251")]
		internal get { } //Length: 96
	}

	[Address(RVA = "0x16DC028", Offset = "0x16DC028", Length = "0x77C")]
	[Token(Token = "0x6000252")]
	private static UriParser() { }

	[Address(RVA = "0x16DC898", Offset = "0x16DC898", Length = "0x40")]
	[Token(Token = "0x6000258")]
	internal UriParser(UriSyntaxFlags flags) { }

	[Address(RVA = "0x16DC8D8", Offset = "0x16DC8D8", Length = "0x2D4")]
	[Token(Token = "0x6000259")]
	internal static UriParser FindOrFetchAsUnknownV1Syntax(string lwrCaseScheme) { }

	[Address(RVA = "0x16DBBC8", Offset = "0x16DBBC8", Length = "0x8")]
	[Token(Token = "0x600024A")]
	internal int get_DefaultPort() { }

	[Address(RVA = "0x16DC82C", Offset = "0x16DC82C", Length = "0x8")]
	[Token(Token = "0x6000253")]
	internal UriSyntaxFlags get_Flags() { }

	[Address(RVA = "0x16DCBAC", Offset = "0x16DCBAC", Length = "0xC")]
	[Token(Token = "0x600025B")]
	internal bool get_IsSimple() { }

	[Address(RVA = "0x16DBBC0", Offset = "0x16DBBC0", Length = "0x8")]
	[Token(Token = "0x6000249")]
	internal string get_SchemeName() { }

	[Address(RVA = "0x16DBA30", Offset = "0x16DBA30", Length = "0x60")]
	[Token(Token = "0x6000251")]
	internal static bool get_ShouldUseLegacyV2Quirks() { }

	[Address(RVA = "0x16DBDF8", Offset = "0x16DBDF8", Length = "0x218")]
	[Token(Token = "0x600024F")]
	protected override string GetComponents(Uri uri, UriComponents components, UriFormat format) { }

	[Address(RVA = "0x16D87C0", Offset = "0x16D87C0", Length = "0xD0")]
	[Token(Token = "0x600025A")]
	internal static UriParser GetSyntax(string lwrCaseScheme) { }

	[Address(RVA = "0x16D8890", Offset = "0x16D8890", Length = "0x1C")]
	[Token(Token = "0x6000255")]
	internal bool InFact(UriSyntaxFlags flags) { }

	[Address(RVA = "0x16DBBD4", Offset = "0x16DBBD4", Length = "0x28")]
	[Token(Token = "0x600024C")]
	protected override void InitializeAndValidate(Uri uri, out UriFormatException parsingError) { }

	[Address(RVA = "0x16DCC20", Offset = "0x16DCC20", Length = "0xC")]
	[Token(Token = "0x6000260")]
	internal string InternalGetComponents(Uri thisUri, UriComponents uriComponents, UriFormat uriFormat) { }

	[Address(RVA = "0x16DCC14", Offset = "0x16DCC14", Length = "0xC")]
	[Token(Token = "0x600025F")]
	internal bool InternalIsBaseOf(Uri thisBaseUri, Uri uriLink) { }

	[Address(RVA = "0x16DCC2C", Offset = "0x16DCC2C", Length = "0xC")]
	[Token(Token = "0x6000261")]
	internal bool InternalIsWellFormedOriginalString(Uri thisUri) { }

	[Address(RVA = "0x16DCBB8", Offset = "0x16DCBB8", Length = "0x44")]
	[Token(Token = "0x600025C")]
	internal UriParser InternalOnNewUri() { }

	[Address(RVA = "0x16DCC08", Offset = "0x16DCC08", Length = "0xC")]
	[Token(Token = "0x600025E")]
	internal string InternalResolve(Uri thisBaseUri, Uri uriLink, out UriFormatException parsingError) { }

	[Address(RVA = "0x16DCBFC", Offset = "0x16DCBFC", Length = "0xC")]
	[Token(Token = "0x600025D")]
	internal void InternalValidate(Uri thisUri, out UriFormatException parsingError) { }

	[Address(RVA = "0x16DC890", Offset = "0x16DC890", Length = "0x8")]
	[Token(Token = "0x6000256")]
	internal bool IsAllSet(UriSyntaxFlags flags) { }

	[Address(RVA = "0x16DBDDC", Offset = "0x16DBDDC", Length = "0x1C")]
	[Token(Token = "0x600024E")]
	protected override bool IsBaseOf(Uri baseUri, Uri relativeUri) { }

	[Address(RVA = "0x16DC834", Offset = "0x16DC834", Length = "0x5C")]
	[Token(Token = "0x6000257")]
	private bool IsFullMatch(UriSyntaxFlags flags, UriSyntaxFlags expected) { }

	[Address(RVA = "0x16DC010", Offset = "0x16DC010", Length = "0x18")]
	[Token(Token = "0x6000250")]
	protected override bool IsWellFormedOriginalString(Uri uri) { }

	[Address(RVA = "0x16D88AC", Offset = "0x16D88AC", Length = "0x8")]
	[Token(Token = "0x6000254")]
	internal bool NotAny(UriSyntaxFlags flags) { }

	[Address(RVA = "0x16DBBD0", Offset = "0x16DBBD0", Length = "0x4")]
	[Token(Token = "0x600024B")]
	protected override UriParser OnNewUri() { }

	[Address(RVA = "0x16DBBFC", Offset = "0x16DBBFC", Length = "0x1E0")]
	[Token(Token = "0x600024D")]
	protected override string Resolve(Uri baseUri, Uri relativeUri, out UriFormatException parsingError) { }

}

