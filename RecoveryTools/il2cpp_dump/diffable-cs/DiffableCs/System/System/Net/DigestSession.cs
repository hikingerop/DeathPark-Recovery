namespace System.Net;

[Token(Token = "0x2000244")]
internal class DigestSession
{
	[Token(Token = "0x4000903")]
	private static RandomNumberGenerator rng; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000904")]
	private DateTime lastUse; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000905")]
	private int _nc; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000906")]
	private HashAlgorithm hash; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000907")]
	private DigestHeaderParser parser; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000908")]
	private string _cnonce; //Field offset: 0x30

	[Token(Token = "0x17000330")]
	public string Algorithm
	{
		[Address(RVA = "0x1778920", Offset = "0x1778920", Length = "0x14")]
		[Token(Token = "0x6000ECB")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000335")]
	public string CNonce
	{
		[Address(RVA = "0x1778984", Offset = "0x1778984", Length = "0xF4")]
		[Token(Token = "0x6000ED0")]
		 get { } //Length: 244
	}

	[Token(Token = "0x17000336")]
	public DateTime LastUse
	{
		[Address(RVA = "0x17795C0", Offset = "0x17795C0", Length = "0x8")]
		[Token(Token = "0x6000ED7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000332")]
	public string Nonce
	{
		[Address(RVA = "0x1778948", Offset = "0x1778948", Length = "0x14")]
		[Token(Token = "0x6000ECD")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000333")]
	public string Opaque
	{
		[Address(RVA = "0x177895C", Offset = "0x177895C", Length = "0x14")]
		[Token(Token = "0x6000ECE")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000334")]
	public string QOP
	{
		[Address(RVA = "0x1778970", Offset = "0x1778970", Length = "0x14")]
		[Token(Token = "0x6000ECF")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000331")]
	public string Realm
	{
		[Address(RVA = "0x1778934", Offset = "0x1778934", Length = "0x14")]
		[Token(Token = "0x6000ECC")]
		 get { } //Length: 20
	}

	[Address(RVA = "0x1778860", Offset = "0x1778860", Length = "0x50")]
	[Token(Token = "0x6000EC9")]
	private static DigestSession() { }

	[Address(RVA = "0x17788B0", Offset = "0x17788B0", Length = "0x70")]
	[Token(Token = "0x6000ECA")]
	public DigestSession() { }

	[Address(RVA = "0x1778FFC", Offset = "0x1778FFC", Length = "0x5C4")]
	[Token(Token = "0x6000ED6")]
	public Authorization Authenticate(WebRequest webRequest, ICredentials credentials) { }

	[Address(RVA = "0x1778920", Offset = "0x1778920", Length = "0x14")]
	[Token(Token = "0x6000ECB")]
	public string get_Algorithm() { }

	[Address(RVA = "0x1778984", Offset = "0x1778984", Length = "0xF4")]
	[Token(Token = "0x6000ED0")]
	public string get_CNonce() { }

	[Address(RVA = "0x17795C0", Offset = "0x17795C0", Length = "0x8")]
	[Token(Token = "0x6000ED7")]
	public DateTime get_LastUse() { }

	[Address(RVA = "0x1778948", Offset = "0x1778948", Length = "0x14")]
	[Token(Token = "0x6000ECD")]
	public string get_Nonce() { }

	[Address(RVA = "0x177895C", Offset = "0x177895C", Length = "0x14")]
	[Token(Token = "0x6000ECE")]
	public string get_Opaque() { }

	[Address(RVA = "0x1778970", Offset = "0x1778970", Length = "0x14")]
	[Token(Token = "0x6000ECF")]
	public string get_QOP() { }

	[Address(RVA = "0x1778934", Offset = "0x1778934", Length = "0x14")]
	[Token(Token = "0x6000ECC")]
	public string get_Realm() { }

	[Address(RVA = "0x1778CA8", Offset = "0x1778CA8", Length = "0x124")]
	[Token(Token = "0x6000ED3")]
	private string HA1(string username, string password) { }

	[Address(RVA = "0x1778DCC", Offset = "0x1778DCC", Length = "0xD0")]
	[Token(Token = "0x6000ED4")]
	private string HA2(HttpWebRequest webRequest) { }

	[Address(RVA = "0x1778B54", Offset = "0x1778B54", Length = "0x154")]
	[Token(Token = "0x6000ED2")]
	private string HashToHexString(string toBeHashed) { }

	[Address(RVA = "0x1778A78", Offset = "0x1778A78", Length = "0xDC")]
	[Token(Token = "0x6000ED1")]
	public bool Parse(string challenge) { }

	[Address(RVA = "0x1778E9C", Offset = "0x1778E9C", Length = "0x160")]
	[Token(Token = "0x6000ED5")]
	private string Response(string username, string password, HttpWebRequest webRequest) { }

}

