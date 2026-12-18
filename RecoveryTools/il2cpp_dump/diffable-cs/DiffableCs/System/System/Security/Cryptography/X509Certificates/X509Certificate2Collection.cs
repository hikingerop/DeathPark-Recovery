namespace System.Security.Cryptography.X509Certificates;

[DefaultMember("Item")]
[Token(Token = "0x20000DF")]
public class X509Certificate2Collection : X509CertificateCollection
{
	[Token(Token = "0x400044F")]
	private static String[] newline_split; //Field offset: 0x0

	[Token(Token = "0x170000E0")]
	public X509Certificate2 Item
	{
		[Address(RVA = "0x170699C", Offset = "0x170699C", Length = "0x124")]
		[Token(Token = "0x6000510")]
		 get { } //Length: 292
	}

	[Address(RVA = "0x1708420", Offset = "0x1708420", Length = "0x8C")]
	[Token(Token = "0x6000517")]
	private static X509Certificate2Collection() { }

	[Address(RVA = "0x17068F0", Offset = "0x17068F0", Length = "0x8")]
	[Token(Token = "0x600050E")]
	public X509Certificate2Collection() { }

	[Address(RVA = "0x1706900", Offset = "0x1706900", Length = "0x2C")]
	[Token(Token = "0x600050F")]
	public X509Certificate2Collection(X509Certificate2Collection certificates) { }

	[Address(RVA = "0x1706AC0", Offset = "0x1706AC0", Length = "0x70")]
	[Token(Token = "0x6000511")]
	public int Add(X509Certificate2 certificate) { }

	[Address(RVA = "0x170692C", Offset = "0x170692C", Length = "0x70")]
	[MonoTODO("Method isn't transactional (like documented)")]
	[Token(Token = "0x6000512")]
	public void AddRange(X509Certificate2Collection certificates) { }

	[Address(RVA = "0x1706B30", Offset = "0x1706B30", Length = "0x314")]
	[Token(Token = "0x6000513")]
	public bool Contains(X509Certificate2 certificate) { }

	[Address(RVA = "0x1707264", Offset = "0x1707264", Length = "0x104C")]
	[MonoTODO("Does not support X509FindType.FindByTemplateName, FindByApplicationPolicy and FindByCertificatePolicy")]
	[Token(Token = "0x6000515")]
	public X509Certificate2Collection Find(X509FindType findType, object findValue, bool validOnly) { }

	[Address(RVA = "0x170699C", Offset = "0x170699C", Length = "0x124")]
	[Token(Token = "0x6000510")]
	public X509Certificate2 get_Item(int index) { }

	[Address(RVA = "0x1708314", Offset = "0x1708314", Length = "0x58")]
	[Token(Token = "0x6000516")]
	public X509Certificate2Enumerator GetEnumerator() { }

	[Address(RVA = "0x1706E44", Offset = "0x1706E44", Length = "0xC4")]
	[Token(Token = "0x6000514")]
	private string GetKeyIdentifier(X509Certificate2 x) { }

}

