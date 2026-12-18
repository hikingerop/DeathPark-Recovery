namespace Mono.Security.X509;

[DefaultMember("Item")]
[Token(Token = "0x200000F")]
public class X509Crl
{
	[Token(Token = "0x2000010")]
	internal class X509CrlEntry
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000047")]
		private Byte[] sn; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000048")]
		private DateTime revocationDate; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000049")]
		private X509ExtensionCollection extensions; //Field offset: 0x20

		[Token(Token = "0x17000028")]
		public X509ExtensionCollection Extensions
		{
			[Address(RVA = "0x11000E0", Offset = "0x11000E0", Length = "0x8")]
			[Token(Token = "0x6000080")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000027")]
		public DateTime RevocationDate
		{
			[Address(RVA = "0x11000D8", Offset = "0x11000D8", Length = "0x8")]
			[Token(Token = "0x600007F")]
			 get { } //Length: 8
		}

		[Token(Token = "0x17000026")]
		public Byte[] SerialNumber
		{
			[Address(RVA = "0x10FFB48", Offset = "0x10FFB48", Length = "0x78")]
			[Token(Token = "0x600007E")]
			 get { } //Length: 120
		}

		[Address(RVA = "0x10FF540", Offset = "0x10FF540", Length = "0xD4")]
		[Token(Token = "0x600007D")]
		internal X509CrlEntry(ASN1 entry) { }

		[Address(RVA = "0x11000E0", Offset = "0x11000E0", Length = "0x8")]
		[Token(Token = "0x6000080")]
		public X509ExtensionCollection get_Extensions() { }

		[Address(RVA = "0x11000D8", Offset = "0x11000D8", Length = "0x8")]
		[Token(Token = "0x600007F")]
		public DateTime get_RevocationDate() { }

		[Address(RVA = "0x10FFB48", Offset = "0x10FFB48", Length = "0x78")]
		[Token(Token = "0x600007E")]
		public Byte[] get_SerialNumber() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400003D")]
	private string issuer; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400003E")]
	private byte version; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400003F")]
	private DateTime thisUpdate; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000040")]
	private DateTime nextUpdate; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000041")]
	private ArrayList entries; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000042")]
	private string signatureOID; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000043")]
	private Byte[] signature; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000044")]
	private X509ExtensionCollection extensions; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000045")]
	private Byte[] encoded; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000046")]
	private Byte[] hash_value; //Field offset: 0x58

	[Token(Token = "0x17000022")]
	public X509ExtensionCollection Extensions
	{
		[Address(RVA = "0x10FF748", Offset = "0x10FF748", Length = "0x8")]
		[Token(Token = "0x6000073")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000023")]
	public Byte[] Hash
	{
		[Address(RVA = "0x10FF750", Offset = "0x10FF750", Length = "0x1C0")]
		[Token(Token = "0x6000074")]
		 get { } //Length: 448
	}

	[Token(Token = "0x17000024")]
	public string IssuerName
	{
		[Address(RVA = "0x10FF910", Offset = "0x10FF910", Length = "0x8")]
		[Token(Token = "0x6000075")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000025")]
	public DateTime NextUpdate
	{
		[Address(RVA = "0x10FF918", Offset = "0x10FF918", Length = "0x8")]
		[Token(Token = "0x6000076")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x10FEDFC", Offset = "0x10FEDFC", Length = "0xF4")]
	[Token(Token = "0x6000071")]
	public X509Crl(Byte[] crl) { }

	[Address(RVA = "0x10FF920", Offset = "0x10FF920", Length = "0x68")]
	[Token(Token = "0x6000077")]
	private bool Compare(Byte[] array1, Byte[] array2) { }

	[Address(RVA = "0x10FF748", Offset = "0x10FF748", Length = "0x8")]
	[Token(Token = "0x6000073")]
	public X509ExtensionCollection get_Extensions() { }

	[Address(RVA = "0x10FF750", Offset = "0x10FF750", Length = "0x1C0")]
	[Token(Token = "0x6000074")]
	public Byte[] get_Hash() { }

	[Address(RVA = "0x10FF910", Offset = "0x10FF910", Length = "0x8")]
	[Token(Token = "0x6000075")]
	public string get_IssuerName() { }

	[Address(RVA = "0x10FF918", Offset = "0x10FF918", Length = "0x8")]
	[Token(Token = "0x6000076")]
	public DateTime get_NextUpdate() { }

	[Address(RVA = "0x10FF988", Offset = "0x10FF988", Length = "0x7C")]
	[Token(Token = "0x6000078")]
	public X509CrlEntry GetCrlEntry(X509Certificate x509) { }

	[Address(RVA = "0x10FFA04", Offset = "0x10FFA04", Length = "0x144")]
	[Token(Token = "0x6000079")]
	public X509CrlEntry GetCrlEntry(Byte[] serialNumber) { }

	[Address(RVA = "0x10FEEF0", Offset = "0x10FEEF0", Length = "0x650")]
	[Token(Token = "0x6000072")]
	private void Parse(Byte[] crl) { }

	[Address(RVA = "0x10FFBC0", Offset = "0x10FFBC0", Length = "0x2C4")]
	[Token(Token = "0x600007A")]
	internal bool VerifySignature(DSA dsa) { }

	[Address(RVA = "0x10FFE84", Offset = "0x10FFE84", Length = "0xD4")]
	[Token(Token = "0x600007B")]
	internal bool VerifySignature(RSA rsa) { }

	[Address(RVA = "0x10FFF58", Offset = "0x10FFF58", Length = "0x180")]
	[Token(Token = "0x600007C")]
	public bool VerifySignature(AsymmetricAlgorithm aa) { }

}

