namespace System;

[Token(Token = "0x2000078")]
[TypeConverter(typeof(UriTypeConverter))]
public class Uri : ISerializable
{
	[Flags]
	[Token(Token = "0x200007D")]
	private enum Check
	{
		None = 0,
		EscapedCanonical = 1,
		DisplayCanonical = 2,
		DotSlashAttn = 4,
		DotSlashEscaped = 128,
		BackslashInPath = 16,
		ReservedFound = 32,
		NotIriCanonical = 64,
		FoundNonAscii = 8,
	}

	[Flags]
	[Token(Token = "0x2000079")]
	private enum Flags
	{
		Zero = 0,
		SchemeNotCanonical = 1,
		UserNotCanonical = 2,
		HostNotCanonical = 4,
		PortNotCanonical = 8,
		PathNotCanonical = 16,
		QueryNotCanonical = 32,
		FragmentNotCanonical = 64,
		CannotDisplayCanonical = 127,
		E_UserNotCanonical = 128,
		E_HostNotCanonical = 256,
		E_PortNotCanonical = 512,
		E_PathNotCanonical = 1024,
		E_QueryNotCanonical = 2048,
		E_FragmentNotCanonical = 4096,
		E_CannotDisplayCanonical = 8064,
		ShouldBeCompressed = 8192,
		FirstSlashAbsent = 16384,
		BackslashInPath = 32768,
		IndexMask = 65535,
		HostTypeMask = 458752,
		HostNotParsed = 0,
		IPv6HostType = 65536,
		IPv4HostType = 131072,
		DnsHostType = 196608,
		UncHostType = 262144,
		BasicHostType = 327680,
		UnusedHostType = 393216,
		UnknownHostType = 458752,
		UserEscaped = 524288,
		AuthorityFound = 1048576,
		HasUserInfo = 2097152,
		LoopbackHost = 4194304,
		NotDefaultPort = 8388608,
		UserDrivenParsing = 16777216,
		CanonicalDnsHost = 33554432,
		ErrorOrParsingRecursion = 67108864,
		DosPath = 134217728,
		UncPath = 268435456,
		ImplicitFile = 536870912,
		MinimalUriInfoSet = 1073741824,
		AllUriInfoSet = 2147483648,
		IdnHost = 4294967296,
		HasUnicode = 8589934592,
		HostUnicodeNormalized = 17179869184,
		RestUnicodeNormalized = 34359738368,
		UnicodeHost = 68719476736,
		IntranetUri = 137438953472,
		UseOrigUncdStrOffset = 274877906944,
		UserIriCanonical = 549755813888,
		PathIriCanonical = 1099511627776,
		QueryIriCanonical = 2199023255552,
		FragmentIriCanonical = 4398046511104,
		IriCanonical = 8246337208320,
		CompressedSlashes = 17592186044416,
	}

	[Token(Token = "0x200007C")]
	private class MoreInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001CB")]
		public string Path; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001CC")]
		public string Query; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001CD")]
		public string Fragment; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001CE")]
		public string AbsoluteUri; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x40001CF")]
		public int Hash; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40001D0")]
		public string RemoteUrl; //Field offset: 0x38

		[Address(RVA = "0x16DA514", Offset = "0x16DA514", Length = "0x8")]
		[Token(Token = "0x6000237")]
		public MoreInfo() { }

	}

	[Token(Token = "0x200007B")]
	private struct Offset
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40001C3")]
		public ushort Scheme; //Field offset: 0x0
		[FieldOffset(Offset = "0x2")]
		[Token(Token = "0x40001C4")]
		public ushort User; //Field offset: 0x2
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x40001C5")]
		public ushort Host; //Field offset: 0x4
		[FieldOffset(Offset = "0x6")]
		[Token(Token = "0x40001C6")]
		public ushort PortValue; //Field offset: 0x6
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40001C7")]
		public ushort Path; //Field offset: 0x8
		[FieldOffset(Offset = "0xA")]
		[Token(Token = "0x40001C8")]
		public ushort Query; //Field offset: 0xA
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40001C9")]
		public ushort Fragment; //Field offset: 0xC
		[FieldOffset(Offset = "0xE")]
		[Token(Token = "0x40001CA")]
		public ushort End; //Field offset: 0xE

	}

	[Token(Token = "0x200007A")]
	private class UriInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001BD")]
		public string Host; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001BE")]
		public string ScopeId; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001BF")]
		public string String; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40001C0")]
		public Offset Offset; //Field offset: 0x28
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x40001C1")]
		public string DnsSafeHost; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x40001C2")]
		public MoreInfo MoreInfo; //Field offset: 0x40

		[Address(RVA = "0x16DA50C", Offset = "0x16DA50C", Length = "0x8")]
		[Token(Token = "0x6000236")]
		public UriInfo() { }

	}

	[Token(Token = "0x4000168")]
	public static readonly string UriSchemeFile; //Field offset: 0x0
	[Token(Token = "0x4000169")]
	public static readonly string UriSchemeFtp; //Field offset: 0x8
	[Token(Token = "0x400016A")]
	public static readonly string UriSchemeGopher; //Field offset: 0x10
	[Token(Token = "0x400016B")]
	public static readonly string UriSchemeHttp; //Field offset: 0x18
	[Token(Token = "0x400016C")]
	public static readonly string UriSchemeHttps; //Field offset: 0x20
	[Token(Token = "0x400016D")]
	internal static readonly string UriSchemeWs; //Field offset: 0x28
	[Token(Token = "0x400016E")]
	internal static readonly string UriSchemeWss; //Field offset: 0x30
	[Token(Token = "0x400016F")]
	public static readonly string UriSchemeMailto; //Field offset: 0x38
	[Token(Token = "0x4000170")]
	public static readonly string UriSchemeNews; //Field offset: 0x40
	[Token(Token = "0x4000171")]
	public static readonly string UriSchemeNntp; //Field offset: 0x48
	[Token(Token = "0x4000172")]
	public static readonly string UriSchemeNetTcp; //Field offset: 0x50
	[Token(Token = "0x4000173")]
	public static readonly string UriSchemeNetPipe; //Field offset: 0x58
	[Token(Token = "0x4000174")]
	public static readonly string SchemeDelimiter; //Field offset: 0x60
	[Token(Token = "0x400017C")]
	private static bool s_ConfigInitialized; //Field offset: 0x68
	[Token(Token = "0x400017D")]
	private static bool s_ConfigInitializing; //Field offset: 0x69
	[Token(Token = "0x400017E")]
	private static UriIdnScope s_IdnScope; //Field offset: 0x6C
	[Token(Token = "0x400017F")]
	private static bool s_IriParsing; //Field offset: 0x70
	[Token(Token = "0x4000180")]
	private static bool useDotNetRelativeOrAbsolute; //Field offset: 0x71
	[Token(Token = "0x4000181")]
	internal static readonly bool IsWindowsFileSystem; //Field offset: 0x72
	[Token(Token = "0x4000182")]
	private static object s_initLock; //Field offset: 0x78
	[Token(Token = "0x4000183")]
	internal static readonly Char[] HexLowerChars; //Field offset: 0x80
	[Token(Token = "0x4000184")]
	private static readonly Char[] _WSchars; //Field offset: 0x88
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000175")]
	private string m_String; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000176")]
	private string m_originalUnicodeString; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000177")]
	private UriParser m_Syntax; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000178")]
	private string m_DnsSafeHost; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000179")]
	private Flags m_Flags; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400017A")]
	private UriInfo m_Info; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400017B")]
	private bool m_iriParsing; //Field offset: 0x40

	[Token(Token = "0x17000061")]
	public string AbsolutePath
	{
		[Address(RVA = "0x16B456C", Offset = "0x16B456C", Length = "0xC0")]
		[Token(Token = "0x60001D8")]
		 get { } //Length: 192
	}

	[Token(Token = "0x17000063")]
	public string AbsoluteUri
	{
		[Address(RVA = "0x16B46D4", Offset = "0x16B46D4", Length = "0xFC")]
		[Token(Token = "0x60001DA")]
		 get { } //Length: 252
	}

	[Token(Token = "0x1700005E")]
	private bool AllowIdn
	{
		[Address(RVA = "0x16B0F28", Offset = "0x16B0F28", Length = "0xBC")]
		[Token(Token = "0x60001C1")]
		private get { } //Length: 188
	}

	[Token(Token = "0x17000065")]
	public string Authority
	{
		[Address(RVA = "0x16B4E5C", Offset = "0x16B4E5C", Length = "0x6C")]
		[Token(Token = "0x60001DC")]
		 get { } //Length: 108
	}

	[Token(Token = "0x17000075")]
	public string DnsSafeHost
	{
		[Address(RVA = "0x16B60C0", Offset = "0x16B60C0", Length = "0x240")]
		[Token(Token = "0x60001EF")]
		 get { } //Length: 576
	}

	[Token(Token = "0x17000071")]
	public string Fragment
	{
		[Address(RVA = "0x16B5F10", Offset = "0x16B5F10", Length = "0x100")]
		[Token(Token = "0x60001EB")]
		 get { } //Length: 256
	}

	[Token(Token = "0x17000079")]
	internal bool HasAuthority
	{
		[Address(RVA = "0x16BC348", Offset = "0x16BC348", Length = "0xC")]
		[Token(Token = "0x6000219")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x1700006D")]
	public string Host
	{
		[Address(RVA = "0x16B54BC", Offset = "0x16B54BC", Length = "0x6C")]
		[Token(Token = "0x60001E4")]
		 get { } //Length: 108
	}

	[Token(Token = "0x17000066")]
	public UriHostNameType HostNameType
	{
		[Address(RVA = "0x16B4EC8", Offset = "0x16B4EC8", Length = "0xF8")]
		[Token(Token = "0x60001DD")]
		 get { } //Length: 248
	}

	[Token(Token = "0x1700005B")]
	private Flags HostType
	{
		[Address(RVA = "0x16B0E78", Offset = "0x16B0E78", Length = "0xC")]
		[Token(Token = "0x60001BD")]
		private get { } //Length: 12
	}

	[Token(Token = "0x1700006E")]
	private static object InitializeLock
	{
		[Address(RVA = "0x16B5540", Offset = "0x16B5540", Length = "0xCC")]
		[Token(Token = "0x60001E6")]
		private get { } //Length: 204
	}

	[Token(Token = "0x17000076")]
	public bool IsAbsoluteUri
	{
		[Address(RVA = "0x16B2AA8", Offset = "0x16B2AA8", Length = "0x10")]
		[Token(Token = "0x60001F0")]
		 get { } //Length: 16
	}

	[Token(Token = "0x17000067")]
	public bool IsDefaultPort
	{
		[Address(RVA = "0x16B4FC0", Offset = "0x16B4FC0", Length = "0xA8")]
		[Token(Token = "0x60001DE")]
		 get { } //Length: 168
	}

	[Token(Token = "0x17000059")]
	private bool IsDosPath
	{
		[Address(RVA = "0x16B0E60", Offset = "0x16B0E60", Length = "0xC")]
		[Token(Token = "0x60001BB")]
		private get { } //Length: 12
	}

	[Token(Token = "0x17000068")]
	public bool IsFile
	{
		[Address(RVA = "0x16B5068", Offset = "0x16B5068", Length = "0xC0")]
		[Token(Token = "0x60001DF")]
		 get { } //Length: 192
	}

	[Token(Token = "0x17000057")]
	private bool IsImplicitFile
	{
		[Address(RVA = "0x16B0E44", Offset = "0x16B0E44", Length = "0xC")]
		[Token(Token = "0x60001B9")]
		private get { } //Length: 12
	}

	[Token(Token = "0x17000069")]
	public bool IsLoopback
	{
		[Address(RVA = "0x16B5128", Offset = "0x16B5128", Length = "0x80")]
		[Token(Token = "0x60001E0")]
		 get { } //Length: 128
	}

	[Token(Token = "0x1700005D")]
	private bool IsNotAbsoluteUri
	{
		[Address(RVA = "0x16B0E8C", Offset = "0x16B0E8C", Length = "0x10")]
		[Token(Token = "0x60001BF")]
		private get { } //Length: 16
	}

	[Token(Token = "0x1700006C")]
	public bool IsUnc
	{
		[Address(RVA = "0x16B5450", Offset = "0x16B5450", Length = "0x6C")]
		[Token(Token = "0x60001E3")]
		 get { } //Length: 108
	}

	[Token(Token = "0x17000058")]
	private bool IsUncOrDosPath
	{
		[Address(RVA = "0x16B0E50", Offset = "0x16B0E50", Length = "0x10")]
		[Token(Token = "0x60001BA")]
		private get { } //Length: 16
	}

	[Token(Token = "0x1700005A")]
	private bool IsUncPath
	{
		[Address(RVA = "0x16B0E6C", Offset = "0x16B0E6C", Length = "0xC")]
		[Token(Token = "0x60001BC")]
		private get { } //Length: 12
	}

	[Token(Token = "0x17000064")]
	public string LocalPath
	{
		[Address(RVA = "0x16B47D0", Offset = "0x16B47D0", Length = "0x64")]
		[Token(Token = "0x60001DB")]
		 get { } //Length: 100
	}

	[Token(Token = "0x17000074")]
	public string OriginalString
	{
		[Address(RVA = "0x16B3830", Offset = "0x16B3830", Length = "0x28")]
		[Token(Token = "0x60001EE")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000073")]
	private bool OriginalStringSwitched
	{
		[Address(RVA = "0x16B6078", Offset = "0x16B6078", Length = "0x48")]
		[Token(Token = "0x60001ED")]
		private get { } //Length: 72
	}

	[Token(Token = "0x1700006A")]
	public string PathAndQuery
	{
		[Address(RVA = "0x16B51A8", Offset = "0x16B51A8", Length = "0xC8")]
		[Token(Token = "0x60001E1")]
		 get { } //Length: 200
	}

	[Token(Token = "0x1700006F")]
	public int Port
	{
		[Address(RVA = "0x16B5D4C", Offset = "0x16B5D4C", Length = "0xC4")]
		[Token(Token = "0x60001E9")]
		 get { } //Length: 196
	}

	[Token(Token = "0x17000062")]
	private string PrivateAbsolutePath
	{
		[Address(RVA = "0x16B462C", Offset = "0x16B462C", Length = "0xA8")]
		[Token(Token = "0x60001D9")]
		private get { } //Length: 168
	}

	[Token(Token = "0x17000070")]
	public string Query
	{
		[Address(RVA = "0x16B5E10", Offset = "0x16B5E10", Length = "0x100")]
		[Token(Token = "0x60001EA")]
		 get { } //Length: 256
	}

	[Token(Token = "0x17000072")]
	public string Scheme
	{
		[Address(RVA = "0x16B6010", Offset = "0x16B6010", Length = "0x68")]
		[Token(Token = "0x60001EC")]
		 get { } //Length: 104
	}

	[Token(Token = "0x17000060")]
	private ushort SecuredPathIndex
	{
		[Address(RVA = "0x16B10F0", Offset = "0x16B10F0", Length = "0x54")]
		[Token(Token = "0x60001C6")]
		private get { } //Length: 84
	}

	[Token(Token = "0x1700006B")]
	public String[] Segments
	{
		[Address(RVA = "0x16B5270", Offset = "0x16B5270", Length = "0x1E0")]
		[Token(Token = "0x60001E2")]
		 get { } //Length: 480
	}

	[Token(Token = "0x1700005C")]
	private UriParser Syntax
	{
		[Address(RVA = "0x16B0E84", Offset = "0x16B0E84", Length = "0x8")]
		[Token(Token = "0x60001BE")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700005F")]
	internal bool UserDrivenParsing
	{
		[Address(RVA = "0x16B10D0", Offset = "0x16B10D0", Length = "0xC")]
		[Token(Token = "0x60001C4")]
		internal get { } //Length: 12
	}

	[Token(Token = "0x17000077")]
	public bool UserEscaped
	{
		[Address(RVA = "0x16B6300", Offset = "0x16B6300", Length = "0xC")]
		[Token(Token = "0x60001F1")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000078")]
	public string UserInfo
	{
		[Address(RVA = "0x16B630C", Offset = "0x16B630C", Length = "0x6C")]
		[Token(Token = "0x60001F2")]
		 get { } //Length: 108
	}

	[Address(RVA = "0x16BDD4C", Offset = "0x16BDD4C", Length = "0x304")]
	[Token(Token = "0x6000235")]
	private static Uri() { }

	[Address(RVA = "0x16B438C", Offset = "0x16B438C", Length = "0x108")]
	[Token(Token = "0x60001D5")]
	protected Uri(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x16B29E8", Offset = "0x16B29E8", Length = "0xC0")]
	[Token(Token = "0x60001D0")]
	public Uri(Uri baseUri, string relativeUri) { }

	[Address(RVA = "0x16B2964", Offset = "0x16B2964", Length = "0x84")]
	[Token(Token = "0x60001CF")]
	public Uri(string uriString, UriKind uriKind) { }

	[Address(RVA = "0x16B2740", Offset = "0x16B2740", Length = "0x80")]
	[Token(Token = "0x60001CE")]
	public Uri(string uriString) { }

	[Address(RVA = "0x16B3284", Offset = "0x16B3284", Length = "0x228")]
	[Token(Token = "0x60001D2")]
	public Uri(Uri baseUri, Uri relativeUri) { }

	[Address(RVA = "0x16BDA60", Offset = "0x16BDA60", Length = "0x40")]
	[Token(Token = "0x600022D")]
	private Uri(Flags flags, UriParser uriParser, string uri) { }

	[Address(RVA = "0x16B0FF4", Offset = "0x16B0FF4", Length = "0xC8")]
	[Token(Token = "0x60001C2")]
	private bool AllowIdnStatic(UriParser syntax, Flags flags) { }

	[Address(RVA = "0x16B6594", Offset = "0x16B6594", Length = "0xA0")]
	[Token(Token = "0x6000217")]
	internal static int CalculateCaseInsensitiveHashCode(string text) { }

	[Address(RVA = "0x16B7E74", Offset = "0x16B7E74", Length = "0xE84")]
	[Token(Token = "0x600020E")]
	private ushort CheckAuthorityHelper(Char* pString, ushort idx, ushort length, ref ParsingError err, ref Flags flags, UriParser syntax, ref string newHost) { }

	[Address(RVA = "0x16BBCA4", Offset = "0x16BBCA4", Length = "0x2BC")]
	[Token(Token = "0x6000210")]
	private void CheckAuthorityHelperHandleAnyHostIri(Char* pString, int startInput, int end, bool iriParsing, bool hasUnicode, UriParser syntax, ref Flags flags, ref string newHost, ref ParsingError err) { }

	[Address(RVA = "0x16BB954", Offset = "0x16BB954", Length = "0x350")]
	[Token(Token = "0x600020F")]
	private void CheckAuthorityHelperHandleDnsIri(Char* pString, ushort start, int end, int startInput, bool iriParsing, bool hasUnicode, UriParser syntax, string userInfoString, ref Flags flags, ref bool justNormalized, ref string newHost, ref ParsingError err) { }

	[Address(RVA = "0x16B93CC", Offset = "0x16B93CC", Length = "0x3EC")]
	[Token(Token = "0x6000213")]
	private Check CheckCanonical(Char* str, ref ushort idx, ushort end, char delim) { }

	[Address(RVA = "0x16B6FA0", Offset = "0x16B6FA0", Length = "0xB8")]
	[Token(Token = "0x60001FB")]
	private static bool CheckForColonInFirstPathSegment(string uriString) { }

	[Address(RVA = "0x16BC8BC", Offset = "0x16BC8BC", Length = "0xE0")]
	[Token(Token = "0x6000221")]
	private bool CheckForConfigLoad(string data) { }

	[Address(RVA = "0x16BCABC", Offset = "0x16BCABC", Length = "0x1D8")]
	[Token(Token = "0x6000223")]
	private bool CheckForEscapedUnreserved(string data) { }

	[Address(RVA = "0x16BC99C", Offset = "0x16BC99C", Length = "0x120")]
	[Token(Token = "0x6000222")]
	private bool CheckForUnicode(string data) { }

	[Address(RVA = "0x16BB410", Offset = "0x16BB410", Length = "0x544")]
	[Token(Token = "0x600020C")]
	private static bool CheckKnownSchemes(Int64* lptr, ushort nChars, ref UriParser syntax) { }

	[Address(RVA = "0x16B36E8", Offset = "0x16B36E8", Length = "0x148")]
	[Token(Token = "0x600020D")]
	private static ParsingError CheckSchemeSyntax(Char* ptr, ushort length, ref UriParser syntax) { }

	[Address(RVA = "0x16B3858", Offset = "0x16B3858", Length = "0x998")]
	[Token(Token = "0x6000218")]
	private static string CombineUri(Uri basePart, string relativePart, UriFormat uriFormat) { }

	[Address(RVA = "0x16B57B0", Offset = "0x16B57B0", Length = "0x4CC")]
	[Token(Token = "0x6000216")]
	private static Char[] Compress(Char[] dest, ushort start, ref int destLength, UriParser syntax) { }

	[Address(RVA = "0x16BCC94", Offset = "0x16BCC94", Length = "0x260")]
	[Token(Token = "0x600022E")]
	internal static Uri CreateHelper(string uriString, bool dontEscape, UriKind uriKind, ref UriFormatException e) { }

	[Address(RVA = "0x16B234C", Offset = "0x16B234C", Length = "0x3F4")]
	[Token(Token = "0x6000202")]
	private void CreateHostString() { }

	[Address(RVA = "0x16B91F0", Offset = "0x16B91F0", Length = "0x1DC")]
	[Token(Token = "0x6000203")]
	private static string CreateHostStringHelper(string str, ushort idx, ushort end, ref Flags flags, ref string scopeId) { }

	[Address(RVA = "0x16B27C0", Offset = "0x16B27C0", Length = "0x1A4")]
	[Token(Token = "0x600021F")]
	private void CreateThis(string uri, bool dontEscape, UriKind uriKind) { }

	[Address(RVA = "0x16B316C", Offset = "0x16B316C", Length = "0x118")]
	[Token(Token = "0x6000234")]
	private void CreateThisFromUri(Uri otherUri) { }

	[Address(RVA = "0x16B2AB8", Offset = "0x16B2AB8", Length = "0x194")]
	[Token(Token = "0x60001D1")]
	private void CreateUri(Uri baseUri, string relativeUri, bool dontEscape) { }

	[Address(RVA = "0x16B1184", Offset = "0x16B1184", Length = "0x5A4")]
	[Token(Token = "0x6000201")]
	private void CreateUriInfo(Flags cF) { }

	[Address(RVA = "0x16B22EC", Offset = "0x16B22EC", Length = "0x60")]
	[Token(Token = "0x60001CD")]
	private void EnsureHostString(bool allowDnsOptimization) { }

	[Address(RVA = "0x16B1728", Offset = "0x16B1728", Length = "0x10")]
	[Token(Token = "0x60001CC")]
	private void EnsureParseRemaining() { }

	[Address(RVA = "0x16B1160", Offset = "0x16B1160", Length = "0x24")]
	[Token(Token = "0x60001CB")]
	private UriInfo EnsureUriInfo() { }

	[Address(RVA = "0x16B6950", Offset = "0x16B6950", Length = "0x598")]
	[Token(Token = "0x60001FA")]
	public virtual bool Equals(object comparand) { }

	[Address(RVA = "0x16BB3BC", Offset = "0x16BB3BC", Length = "0x54")]
	[Token(Token = "0x600022C")]
	internal string EscapeUnescapeIri(string input, int start, int end, UriComponents component) { }

	[Address(RVA = "0x16BC0C4", Offset = "0x16BC0C4", Length = "0x8C")]
	[Token(Token = "0x6000212")]
	private void FindEndOfComponent(Char* str, ref ushort idx, ushort end, char delim) { }

	[Address(RVA = "0x16BB36C", Offset = "0x16BB36C", Length = "0x50")]
	[Token(Token = "0x6000211")]
	private void FindEndOfComponent(string input, ref ushort idx, ushort end, char delim) { }

	[Address(RVA = "0x16B63D0", Offset = "0x16B63D0", Length = "0x8C")]
	[Token(Token = "0x60001F5")]
	public static int FromHex(char digit) { }

	[Address(RVA = "0x16B456C", Offset = "0x16B456C", Length = "0xC0")]
	[Token(Token = "0x60001D8")]
	public string get_AbsolutePath() { }

	[Address(RVA = "0x16B46D4", Offset = "0x16B46D4", Length = "0xFC")]
	[Token(Token = "0x60001DA")]
	public string get_AbsoluteUri() { }

	[Address(RVA = "0x16B0F28", Offset = "0x16B0F28", Length = "0xBC")]
	[Token(Token = "0x60001C1")]
	private bool get_AllowIdn() { }

	[Address(RVA = "0x16B4E5C", Offset = "0x16B4E5C", Length = "0x6C")]
	[Token(Token = "0x60001DC")]
	public string get_Authority() { }

	[Address(RVA = "0x16B60C0", Offset = "0x16B60C0", Length = "0x240")]
	[Token(Token = "0x60001EF")]
	public string get_DnsSafeHost() { }

	[Address(RVA = "0x16B5F10", Offset = "0x16B5F10", Length = "0x100")]
	[Token(Token = "0x60001EB")]
	public string get_Fragment() { }

	[Address(RVA = "0x16BC348", Offset = "0x16BC348", Length = "0xC")]
	[Token(Token = "0x6000219")]
	internal bool get_HasAuthority() { }

	[Address(RVA = "0x16B54BC", Offset = "0x16B54BC", Length = "0x6C")]
	[Token(Token = "0x60001E4")]
	public string get_Host() { }

	[Address(RVA = "0x16B4EC8", Offset = "0x16B4EC8", Length = "0xF8")]
	[Token(Token = "0x60001DD")]
	public UriHostNameType get_HostNameType() { }

	[Address(RVA = "0x16B0E78", Offset = "0x16B0E78", Length = "0xC")]
	[Token(Token = "0x60001BD")]
	private Flags get_HostType() { }

	[Address(RVA = "0x16B5540", Offset = "0x16B5540", Length = "0xCC")]
	[Token(Token = "0x60001E6")]
	private static object get_InitializeLock() { }

	[Address(RVA = "0x16B2AA8", Offset = "0x16B2AA8", Length = "0x10")]
	[Token(Token = "0x60001F0")]
	public bool get_IsAbsoluteUri() { }

	[Address(RVA = "0x16B4FC0", Offset = "0x16B4FC0", Length = "0xA8")]
	[Token(Token = "0x60001DE")]
	public bool get_IsDefaultPort() { }

	[Address(RVA = "0x16B0E60", Offset = "0x16B0E60", Length = "0xC")]
	[Token(Token = "0x60001BB")]
	private bool get_IsDosPath() { }

	[Address(RVA = "0x16B5068", Offset = "0x16B5068", Length = "0xC0")]
	[Token(Token = "0x60001DF")]
	public bool get_IsFile() { }

	[Address(RVA = "0x16B0E44", Offset = "0x16B0E44", Length = "0xC")]
	[Token(Token = "0x60001B9")]
	private bool get_IsImplicitFile() { }

	[Address(RVA = "0x16B5128", Offset = "0x16B5128", Length = "0x80")]
	[Token(Token = "0x60001E0")]
	public bool get_IsLoopback() { }

	[Address(RVA = "0x16B0E8C", Offset = "0x16B0E8C", Length = "0x10")]
	[Token(Token = "0x60001BF")]
	private bool get_IsNotAbsoluteUri() { }

	[Address(RVA = "0x16B5450", Offset = "0x16B5450", Length = "0x6C")]
	[Token(Token = "0x60001E3")]
	public bool get_IsUnc() { }

	[Address(RVA = "0x16B0E50", Offset = "0x16B0E50", Length = "0x10")]
	[Token(Token = "0x60001BA")]
	private bool get_IsUncOrDosPath() { }

	[Address(RVA = "0x16B0E6C", Offset = "0x16B0E6C", Length = "0xC")]
	[Token(Token = "0x60001BC")]
	private bool get_IsUncPath() { }

	[Address(RVA = "0x16B47D0", Offset = "0x16B47D0", Length = "0x64")]
	[Token(Token = "0x60001DB")]
	public string get_LocalPath() { }

	[Address(RVA = "0x16B3830", Offset = "0x16B3830", Length = "0x28")]
	[Token(Token = "0x60001EE")]
	public string get_OriginalString() { }

	[Address(RVA = "0x16B6078", Offset = "0x16B6078", Length = "0x48")]
	[Token(Token = "0x60001ED")]
	private bool get_OriginalStringSwitched() { }

	[Address(RVA = "0x16B51A8", Offset = "0x16B51A8", Length = "0xC8")]
	[Token(Token = "0x60001E1")]
	public string get_PathAndQuery() { }

	[Address(RVA = "0x16B5D4C", Offset = "0x16B5D4C", Length = "0xC4")]
	[Token(Token = "0x60001E9")]
	public int get_Port() { }

	[Address(RVA = "0x16B462C", Offset = "0x16B462C", Length = "0xA8")]
	[Token(Token = "0x60001D9")]
	private string get_PrivateAbsolutePath() { }

	[Address(RVA = "0x16B5E10", Offset = "0x16B5E10", Length = "0x100")]
	[Token(Token = "0x60001EA")]
	public string get_Query() { }

	[Address(RVA = "0x16B6010", Offset = "0x16B6010", Length = "0x68")]
	[Token(Token = "0x60001EC")]
	public string get_Scheme() { }

	[Address(RVA = "0x16B10F0", Offset = "0x16B10F0", Length = "0x54")]
	[Token(Token = "0x60001C6")]
	private ushort get_SecuredPathIndex() { }

	[Address(RVA = "0x16B5270", Offset = "0x16B5270", Length = "0x1E0")]
	[Token(Token = "0x60001E2")]
	public String[] get_Segments() { }

	[Address(RVA = "0x16B0E84", Offset = "0x16B0E84", Length = "0x8")]
	[Token(Token = "0x60001BE")]
	private UriParser get_Syntax() { }

	[Address(RVA = "0x16B10D0", Offset = "0x16B10D0", Length = "0xC")]
	[Token(Token = "0x60001C4")]
	internal bool get_UserDrivenParsing() { }

	[Address(RVA = "0x16B6300", Offset = "0x16B6300", Length = "0xC")]
	[Token(Token = "0x60001F1")]
	public bool get_UserEscaped() { }

	[Address(RVA = "0x16B630C", Offset = "0x16B630C", Length = "0x6C")]
	[Token(Token = "0x60001F2")]
	public string get_UserInfo() { }

	[Address(RVA = "0x16BACF0", Offset = "0x16BACF0", Length = "0x67C")]
	[Token(Token = "0x6000214")]
	private Char[] GetCanonicalPath(Char[] dest, ref int pos, UriFormat formatAs) { }

	[Address(RVA = "0x16B34AC", Offset = "0x16B34AC", Length = "0x23C")]
	[Token(Token = "0x60001D3")]
	private static ParsingError GetCombinedString(Uri baseUri, string relativeStr, bool dontEscape, ref string result) { }

	[Address(RVA = "0x16B97B8", Offset = "0x16B97B8", Length = "0x1C8")]
	[Token(Token = "0x6000227")]
	public string GetComponents(UriComponents components, UriFormat format) { }

	[Address(RVA = "0x16B6708", Offset = "0x16B6708", Length = "0x214")]
	[Token(Token = "0x6000231")]
	internal string GetComponentsHelper(UriComponents uriComponents, UriFormat uriFormat) { }

	[Address(RVA = "0x16B9980", Offset = "0x16B9980", Length = "0xC8")]
	[Token(Token = "0x6000206")]
	private string GetEscapedParts(UriComponents uriParts) { }

	[Address(RVA = "0x16B41F0", Offset = "0x16B41F0", Length = "0x19C")]
	[Token(Token = "0x60001D4")]
	private static UriFormatException GetException(ParsingError err) { }

	[Address(RVA = "0x16B645C", Offset = "0x16B645C", Length = "0x138")]
	[Token(Token = "0x60001F6")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x16B8DCC", Offset = "0x16B8DCC", Length = "0x424")]
	[Token(Token = "0x6000204")]
	private void GetHostViaCustomSyntax() { }

	[Address(RVA = "0x16B4834", Offset = "0x16B4834", Length = "0x628")]
	[Token(Token = "0x60001E8")]
	private string GetLocalPath() { }

	[Address(RVA = "0x16B4498", Offset = "0x16B4498", Length = "0xD0")]
	[Token(Token = "0x60001D7")]
	protected void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x16B4568", Offset = "0x16B4568", Length = "0x4")]
	[Token(Token = "0x6000205")]
	internal string GetParts(UriComponents uriParts, UriFormat formatAs) { }

	[Address(RVA = "0x16BD158", Offset = "0x16BD158", Length = "0x218")]
	[Token(Token = "0x6000230")]
	private string GetRelativeSerializationString(UriFormat format) { }

	[Address(RVA = "0x16B5C7C", Offset = "0x16B5C7C", Length = "0xD0")]
	[Token(Token = "0x6000207")]
	private string GetUnescapedParts(UriComponents uriParts, UriFormat formatAs) { }

	[Address(RVA = "0x16B9A48", Offset = "0x16B9A48", Length = "0x5DC")]
	[Token(Token = "0x6000209")]
	private string GetUriPartsFromUserString(UriComponents uriParts) { }

	[Address(RVA = "0x16B1144", Offset = "0x16B1144", Length = "0x10")]
	[Token(Token = "0x60001C8")]
	private bool InFact(Flags flags) { }

	[Address(RVA = "0x16BC3E8", Offset = "0x16BC3E8", Length = "0x4D4")]
	[Token(Token = "0x6000220")]
	private void InitializeUri(ParsingError err, UriKind uriKind, out UriFormatException e) { }

	[Address(RVA = "0x16B560C", Offset = "0x16B560C", Length = "0x1A4")]
	[Token(Token = "0x60001E7")]
	private static void InitializeUriConfig() { }

	[Address(RVA = "0x16B7058", Offset = "0x16B7058", Length = "0xD4")]
	[Token(Token = "0x60001FC")]
	internal static string InternalEscapeString(string rawString) { }

	[Address(RVA = "0x16BD3B4", Offset = "0x16BD3B4", Length = "0x470")]
	[Token(Token = "0x600022A")]
	internal bool InternalIsWellFormedOriginalString() { }

	[Address(RVA = "0x16B0E9C", Offset = "0x16B0E9C", Length = "0x8C")]
	[Token(Token = "0x60001C0")]
	internal static bool IriParsingStatic(UriParser syntax) { }

	[Address(RVA = "0x16B7E5C", Offset = "0x16B7E5C", Length = "0x18")]
	[Token(Token = "0x600021B")]
	private static bool IsAsciiLetter(char character) { }

	[Address(RVA = "0x16BC354", Offset = "0x16BC354", Length = "0x6C")]
	[Token(Token = "0x600021C")]
	internal static bool IsAsciiLetterOrDigit(char character) { }

	[Address(RVA = "0x16BDAA0", Offset = "0x16BDAA0", Length = "0xB4")]
	[Token(Token = "0x6000232")]
	public bool IsBaseOf(Uri uri) { }

	[Address(RVA = "0x16BDB54", Offset = "0x16BDB54", Length = "0x1F8")]
	[Token(Token = "0x6000233")]
	internal bool IsBaseOfHelper(Uri uriLink) { }

	[Address(RVA = "0x16BC3C0", Offset = "0x16BC3C0", Length = "0x28")]
	[Token(Token = "0x600021D")]
	internal static bool IsBidiControlCharacter(char ch) { }

	[Address(RVA = "0x16B6378", Offset = "0x16B6378", Length = "0x28")]
	[Token(Token = "0x60001F3")]
	internal static bool IsGenDelim(char ch) { }

	[Address(RVA = "0x16B63A0", Offset = "0x16B63A0", Length = "0x30")]
	[Token(Token = "0x60001F4")]
	public static bool IsHexDigit(char character) { }

	[Address(RVA = "0x16B10C8", Offset = "0x16B10C8", Length = "0x8")]
	[Token(Token = "0x60001C3")]
	private bool IsIntranet(string schemeHost) { }

	[Address(RVA = "0x16B7E3C", Offset = "0x16B7E3C", Length = "0x20")]
	[Token(Token = "0x600021A")]
	private static bool IsLWS(char ch) { }

	[Address(RVA = "0x16BD370", Offset = "0x16BD370", Length = "0x44")]
	[Token(Token = "0x6000228")]
	public bool IsWellFormedOriginalString() { }

	[Address(RVA = "0x16BD824", Offset = "0x16BD824", Length = "0xA0")]
	[Token(Token = "0x6000229")]
	public static bool IsWellFormedUriString(string uriString, UriKind uriKind) { }

	[Address(RVA = "0x16B0FE4", Offset = "0x16B0FE4", Length = "0x10")]
	[Token(Token = "0x60001C7")]
	private bool NotAny(Flags flags) { }

	[Address(RVA = "0x16B691C", Offset = "0x16B691C", Length = "0x34")]
	[Token(Token = "0x60001F8")]
	public static bool op_Equality(Uri uri1, Uri uri2) { }

	[Address(RVA = "0x16B3124", Offset = "0x16B3124", Length = "0x48")]
	[Token(Token = "0x60001F9")]
	public static bool op_Inequality(Uri uri1, Uri uri2) { }

	[Address(RVA = "0x16B7764", Offset = "0x16B7764", Length = "0x80")]
	[Token(Token = "0x60001FE")]
	internal UriFormatException ParseMinimal() { }

	[Address(RVA = "0x16B1738", Offset = "0x16B1738", Length = "0xBB4")]
	[Token(Token = "0x600020A")]
	private void ParseRemaining() { }

	[Address(RVA = "0x16B712C", Offset = "0x16B712C", Length = "0xD8")]
	[Token(Token = "0x60001FD")]
	private static ParsingError ParseScheme(string uriString, ref Flags flags, ref UriParser syntax) { }

	[Address(RVA = "0x16B7204", Offset = "0x16B7204", Length = "0x560")]
	[Token(Token = "0x600020B")]
	private static ushort ParseSchemeCheckImplicitFile(Char* uriString, ushort length, ref ParsingError err, ref Flags flags, ref UriParser syntax) { }

	[Address(RVA = "0x16B77E4", Offset = "0x16B77E4", Length = "0x658")]
	[Token(Token = "0x60001FF")]
	private ParsingError PrivateParseMinimal() { }

	[Address(RVA = "0x16B8CF8", Offset = "0x16B8CF8", Length = "0xD4")]
	[Token(Token = "0x6000200")]
	private void PrivateParseMinimalIri(string newHost, ushort idx) { }

	[Address(RVA = "0x16BA024", Offset = "0x16BA024", Length = "0xCCC")]
	[Token(Token = "0x6000208")]
	private string ReCreateParts(UriComponents parts, ushort nonCanonical, UriFormat formatAs) { }

	[Address(RVA = "0x16B2C4C", Offset = "0x16B2C4C", Length = "0x4D8")]
	[Token(Token = "0x600022F")]
	internal static Uri ResolveHelper(Uri baseUri, Uri relativeUri, ref string newUriString, ref bool userEscaped, out UriFormatException e) { }

	[Address(RVA = "0x16B10DC", Offset = "0x16B10DC", Length = "0x14")]
	[Token(Token = "0x60001C5")]
	private void SetUserDrivenParsing() { }

	[Address(RVA = "0x16B1154", Offset = "0x16B1154", Length = "0xC")]
	[Token(Token = "0x60001CA")]
	private static bool StaticInFact(Flags allFlags, Flags checkFlags) { }

	[Address(RVA = "0x16B5528", Offset = "0x16B5528", Length = "0x18")]
	[Token(Token = "0x60001E5")]
	private static bool StaticIsFile(UriParser syntax) { }

	[Address(RVA = "0x16B10BC", Offset = "0x16B10BC", Length = "0xC")]
	[Token(Token = "0x60001C9")]
	private static bool StaticNotAny(Flags allFlags, Flags checkFlags) { }

	[Address(RVA = "0x16BBF60", Offset = "0x16BBF60", Length = "0x164")]
	[Token(Token = "0x600021E")]
	internal static string StripBidiControlCharacter(Char* strToClean, int start, int length) { }

	[Address(RVA = "0x16B4494", Offset = "0x16B4494", Length = "0x4")]
	[Token(Token = "0x60001D6")]
	private override void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	[Address(RVA = "0x16B6634", Offset = "0x16B6634", Length = "0xD4")]
	[Token(Token = "0x60001F7")]
	public virtual string ToString() { }

	[Address(RVA = "0x16BCEF4", Offset = "0x16BCEF4", Length = "0xD8")]
	[Token(Token = "0x6000225")]
	public static bool TryCreate(Uri baseUri, string relativeUri, out Uri result) { }

	[Address(RVA = "0x16B6EE8", Offset = "0x16B6EE8", Length = "0xB8")]
	[Token(Token = "0x6000224")]
	public static bool TryCreate(string uriString, UriKind uriKind, out Uri result) { }

	[Address(RVA = "0x16BCFCC", Offset = "0x16BCFCC", Length = "0x18C")]
	[Token(Token = "0x6000226")]
	public static bool TryCreate(Uri baseUri, Uri relativeUri, out Uri result) { }

	[Address(RVA = "0x16BD8C4", Offset = "0x16BD8C4", Length = "0x19C")]
	[Token(Token = "0x600022B")]
	public static string UnescapeDataString(string stringToUnescape) { }

	[Address(RVA = "0x16BC150", Offset = "0x16BC150", Length = "0x1F8")]
	[Token(Token = "0x6000215")]
	private static void UnescapeOnly(Char* pch, int start, ref int end, char ch1, char ch2, char ch3) { }

}

