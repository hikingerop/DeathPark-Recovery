namespace System.Security.Cryptography.X509Certificates;

[DefaultMember("Item")]
[Token(Token = "0x20000E6")]
internal class X509CertificateImplCollection : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000458")]
	private List<X509CertificateImpl> list; //Field offset: 0x10

	[Token(Token = "0x17000102")]
	public int Count
	{
		[Address(RVA = "0x170A95C", Offset = "0x170A95C", Length = "0x48")]
		[Token(Token = "0x600055E")]
		 get { } //Length: 72
	}

	[Token(Token = "0x17000103")]
	public X509CertificateImpl Item
	{
		[Address(RVA = "0x170A9A4", Offset = "0x170A9A4", Length = "0x6C")]
		[Token(Token = "0x600055F")]
		 get { } //Length: 108
	}

	[Address(RVA = "0x1709958", Offset = "0x1709958", Length = "0x80")]
	[Token(Token = "0x600055C")]
	public X509CertificateImplCollection() { }

	[Address(RVA = "0x170A718", Offset = "0x170A718", Length = "0x244")]
	[Token(Token = "0x600055D")]
	private X509CertificateImplCollection(X509CertificateImplCollection other) { }

	[Address(RVA = "0x17099D8", Offset = "0x17099D8", Length = "0x80")]
	[Token(Token = "0x6000560")]
	public void Add(X509CertificateImpl impl, bool takeOwnership) { }

	[Address(RVA = "0x17088AC", Offset = "0x17088AC", Length = "0x58")]
	[Token(Token = "0x6000561")]
	public X509CertificateImplCollection Clone() { }

	[Address(RVA = "0x170AA10", Offset = "0x170AA10", Length = "0x6C")]
	[Token(Token = "0x6000562")]
	public override void Dispose() { }

	[Address(RVA = "0x170AA7C", Offset = "0x170AA7C", Length = "0x2EC")]
	[Token(Token = "0x6000563")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x170AD68", Offset = "0x170AD68", Length = "0x90")]
	[Token(Token = "0x6000564")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x170A95C", Offset = "0x170A95C", Length = "0x48")]
	[Token(Token = "0x600055E")]
	public int get_Count() { }

	[Address(RVA = "0x170A9A4", Offset = "0x170A9A4", Length = "0x6C")]
	[Token(Token = "0x600055F")]
	public X509CertificateImpl get_Item(int index) { }

}

