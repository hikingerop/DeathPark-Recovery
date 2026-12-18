namespace Mono.Security.X509;

[Token(Token = "0x200001A")]
public class X509Stores
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400007C")]
	private string _storePath; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400007D")]
	private bool _newFormat; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400007E")]
	private X509Store _trusted; //Field offset: 0x20

	[Token(Token = "0x17000049")]
	public X509Store TrustedRoot
	{
		[Address(RVA = "0x11042FC", Offset = "0x11042FC", Length = "0xD4")]
		[Token(Token = "0x60000D8")]
		 get { } //Length: 212
	}

	[Address(RVA = "0x1104234", Offset = "0x1104234", Length = "0x30")]
	[Token(Token = "0x60000D7")]
	internal X509Stores(string path, bool newFormat) { }

	[Address(RVA = "0x11042FC", Offset = "0x11042FC", Length = "0xD4")]
	[Token(Token = "0x60000D8")]
	public X509Store get_TrustedRoot() { }

	[Address(RVA = "0x11043D0", Offset = "0x11043D0", Length = "0x114")]
	[Token(Token = "0x60000D9")]
	public X509Store Open(string storeName, bool create) { }

}

