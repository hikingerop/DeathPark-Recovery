namespace System.Net;

[Token(Token = "0x2000228")]
public class CookieContainer
{
	[Token(Token = "0x40008B3")]
	private static readonly HeaderVariantInfo[] HeaderInfo; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008B4")]
	private Hashtable m_domainTable; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008B5")]
	private int m_maxCookieSize; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40008B6")]
	private int m_maxCookies; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008B7")]
	private int m_maxCookiesPerDomain; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40008B8")]
	private int m_count; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008B9")]
	private string m_fqdnMyDomain; //Field offset: 0x28

	[Address(RVA = "0x177119C", Offset = "0x177119C", Length = "0xC4")]
	[Token(Token = "0x6000E3E")]
	private static CookieContainer() { }

	[Address(RVA = "0x176D1CC", Offset = "0x176D1CC", Length = "0xE4")]
	[Token(Token = "0x6000E32")]
	public CookieContainer() { }

	[Address(RVA = "0x176D3DC", Offset = "0x176D3DC", Length = "0x824")]
	[Token(Token = "0x6000E34")]
	internal void Add(Cookie cookie, bool throwOnError) { }

	[Address(RVA = "0x176D2B0", Offset = "0x176D2B0", Length = "0x12C")]
	[Token(Token = "0x6000E33")]
	private void AddRemoveDomain(string key, PathList value) { }

	[Address(RVA = "0x176E1FC", Offset = "0x176E1FC", Length = "0x1398")]
	[Token(Token = "0x6000E35")]
	private bool AgeCookies(string domain) { }

	[Address(RVA = "0x1770390", Offset = "0x1770390", Length = "0x7A4")]
	[Token(Token = "0x6000E3A")]
	private void BuildCookieCollectionFromDomainMatches(Uri uri, bool isSecure, int port, CookieCollection cookies, List<String> domainAttribute, bool matchOnlyPlainCookie) { }

	[Address(RVA = "0x176F9F8", Offset = "0x176F9F8", Length = "0x6A4")]
	[Token(Token = "0x6000E38")]
	internal CookieCollection CookieCutter(Uri uri, string headerName, string setCookieHeader, bool isThrow) { }

	[Address(RVA = "0x176F5BC", Offset = "0x176F5BC", Length = "0x17C")]
	[Token(Token = "0x6000E36")]
	private int ExpireCollection(CookieCollection cc) { }

	[Address(RVA = "0x1770D54", Offset = "0x1770D54", Length = "0xCC")]
	[Token(Token = "0x6000E3C")]
	public string GetCookieHeader(Uri uri) { }

	[Address(RVA = "0x1770E20", Offset = "0x1770E20", Length = "0x37C")]
	[Token(Token = "0x6000E3D")]
	internal string GetCookieHeader(Uri uri, out string optCookie2) { }

	[Address(RVA = "0x177009C", Offset = "0x177009C", Length = "0x2F4")]
	[Token(Token = "0x6000E39")]
	internal CookieCollection InternalGetCookies(Uri uri) { }

	[Address(RVA = "0x176F758", Offset = "0x176F758", Length = "0x2A0")]
	[Token(Token = "0x6000E37")]
	internal bool IsLocalDomain(string host) { }

	[Address(RVA = "0x1770B54", Offset = "0x1770B54", Length = "0x200")]
	[Token(Token = "0x6000E3B")]
	private void MergeUpdateCollections(CookieCollection destination, CookieCollection source, int port, bool isSecure, bool isPlainOnly) { }

}

