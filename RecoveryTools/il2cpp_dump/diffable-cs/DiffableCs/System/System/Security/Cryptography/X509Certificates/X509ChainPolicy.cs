namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000ED")]
public sealed class X509ChainPolicy
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000470")]
	private OidCollection apps; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000471")]
	private OidCollection cert; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000472")]
	private X509CertificateCollection store; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000473")]
	private X509Certificate2Collection store2; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000474")]
	private X509RevocationFlag rflag; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000475")]
	private X509RevocationMode mode; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000476")]
	private TimeSpan timeout; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000477")]
	private X509VerificationFlags vflags; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000478")]
	private DateTime vtime; //Field offset: 0x48

	[Token(Token = "0x1700011D")]
	public X509Certificate2Collection ExtraStore
	{
		[Address(RVA = "0x170CEB0", Offset = "0x170CEB0", Length = "0x21C")]
		[Token(Token = "0x60005BB")]
		 get { } //Length: 540
	}

	[Token(Token = "0x1700011E")]
	public X509RevocationFlag RevocationFlag
	{
		[Address(RVA = "0x170EF1C", Offset = "0x170EF1C", Length = "0x8")]
		[Token(Token = "0x60005BC")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700011F")]
	public X509RevocationMode RevocationMode
	{
		[Address(RVA = "0x170EF24", Offset = "0x170EF24", Length = "0x8")]
		[Token(Token = "0x60005BD")]
		 get { } //Length: 8
		[Address(RVA = "0x170EF2C", Offset = "0x170EF2C", Length = "0x5C")]
		[Token(Token = "0x60005BE")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000120")]
	public X509VerificationFlags VerificationFlags
	{
		[Address(RVA = "0x170EF88", Offset = "0x170EF88", Length = "0x8")]
		[Token(Token = "0x60005BF")]
		 get { } //Length: 8
		[Address(RVA = "0x170EF90", Offset = "0x170EF90", Length = "0x5C")]
		[Token(Token = "0x60005C0")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000121")]
	public DateTime VerificationTime
	{
		[Address(RVA = "0x170EFEC", Offset = "0x170EFEC", Length = "0x8")]
		[Token(Token = "0x60005C1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x170BFC4", Offset = "0x170BFC4", Length = "0x1C")]
	[Token(Token = "0x60005BA")]
	public X509ChainPolicy() { }

	[Address(RVA = "0x170CEB0", Offset = "0x170CEB0", Length = "0x21C")]
	[Token(Token = "0x60005BB")]
	public X509Certificate2Collection get_ExtraStore() { }

	[Address(RVA = "0x170EF1C", Offset = "0x170EF1C", Length = "0x8")]
	[Token(Token = "0x60005BC")]
	public X509RevocationFlag get_RevocationFlag() { }

	[Address(RVA = "0x170EF24", Offset = "0x170EF24", Length = "0x8")]
	[Token(Token = "0x60005BD")]
	public X509RevocationMode get_RevocationMode() { }

	[Address(RVA = "0x170EF88", Offset = "0x170EF88", Length = "0x8")]
	[Token(Token = "0x60005BF")]
	public X509VerificationFlags get_VerificationFlags() { }

	[Address(RVA = "0x170EFEC", Offset = "0x170EFEC", Length = "0x8")]
	[Token(Token = "0x60005C1")]
	public DateTime get_VerificationTime() { }

	[Address(RVA = "0x170EE34", Offset = "0x170EE34", Length = "0xE8")]
	[Token(Token = "0x60005C2")]
	public void Reset() { }

	[Address(RVA = "0x170EF2C", Offset = "0x170EF2C", Length = "0x5C")]
	[Token(Token = "0x60005BE")]
	public void set_RevocationMode(X509RevocationMode value) { }

	[Address(RVA = "0x170EF90", Offset = "0x170EF90", Length = "0x5C")]
	[Token(Token = "0x60005C0")]
	public void set_VerificationFlags(X509VerificationFlags value) { }

}

