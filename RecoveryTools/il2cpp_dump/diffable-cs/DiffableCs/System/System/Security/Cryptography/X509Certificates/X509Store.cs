namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000F5")]
public sealed class X509Store : IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000486")]
	private string _name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000487")]
	private StoreLocation _location; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000488")]
	private X509Certificate2Collection list; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000489")]
	private OpenFlags _flags; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400048A")]
	private X509Store store; //Field offset: 0x30

	[Token(Token = "0x1700012C")]
	public X509Certificate2Collection Certificates
	{
		[Address(RVA = "0x1710A48", Offset = "0x1710A48", Length = "0x80")]
		[Token(Token = "0x60005F3")]
		 get { } //Length: 128
	}

	[Token(Token = "0x1700012D")]
	private X509Stores Factory
	{
		[Address(RVA = "0x1710AC8", Offset = "0x1710AC8", Length = "0x1C")]
		[Token(Token = "0x60005F4")]
		private get { } //Length: 28
	}

	[Token(Token = "0x1700012E")]
	internal X509Store Store
	{
		[Address(RVA = "0x1710AE4", Offset = "0x1710AE4", Length = "0x8")]
		[Token(Token = "0x60005F5")]
		internal get { } //Length: 8
	}

	[Address(RVA = "0x171091C", Offset = "0x171091C", Length = "0x12C")]
	[Token(Token = "0x60005F2")]
	public X509Store(StoreName storeName, StoreLocation storeLocation) { }

	[Address(RVA = "0x1710AEC", Offset = "0x1710AEC", Length = "0x1C")]
	[Token(Token = "0x60005F6")]
	public void Close() { }

	[Address(RVA = "0x1710B08", Offset = "0x1710B08", Length = "0x1C")]
	[Token(Token = "0x60005F7")]
	public override void Dispose() { }

	[Address(RVA = "0x1710A48", Offset = "0x1710A48", Length = "0x80")]
	[Token(Token = "0x60005F3")]
	public X509Certificate2Collection get_Certificates() { }

	[Address(RVA = "0x1710AC8", Offset = "0x1710AC8", Length = "0x1C")]
	[Token(Token = "0x60005F4")]
	private X509Stores get_Factory() { }

	[Address(RVA = "0x1710AE4", Offset = "0x1710AE4", Length = "0x8")]
	[Token(Token = "0x60005F5")]
	internal X509Store get_Store() { }

	[Address(RVA = "0x1710B24", Offset = "0x1710B24", Length = "0x3AC")]
	[Token(Token = "0x60005F8")]
	public void Open(OpenFlags flags) { }

}

