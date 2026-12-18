namespace Mono.Security.X509;

[Token(Token = "0x200000C")]
public class PKCS12 : ICloneable
{
	[Token(Token = "0x200000D")]
	internal class DeriveBytes
	{
		[Token(Token = "0x4000026")]
		private static Byte[] keyDiversifier; //Field offset: 0x0
		[Token(Token = "0x4000027")]
		private static Byte[] ivDiversifier; //Field offset: 0x8
		[Token(Token = "0x4000028")]
		private static Byte[] macDiversifier; //Field offset: 0x10
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000029")]
		private string _hashName; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400002A")]
		private int _iterations; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400002B")]
		private Byte[] _password; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400002C")]
		private Byte[] _salt; //Field offset: 0x28

		[Token(Token = "0x1700001E")]
		public string HashName
		{
			[Address(RVA = "0x10FDA38", Offset = "0x10FDA38", Length = "0x8")]
			[Token(Token = "0x6000063")]
			 set { } //Length: 8
		}

		[Token(Token = "0x1700001F")]
		public int IterationCount
		{
			[Address(RVA = "0x10FDA40", Offset = "0x10FDA40", Length = "0x8")]
			[Token(Token = "0x6000064")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000020")]
		public Byte[] Password
		{
			[Address(RVA = "0x10F96F0", Offset = "0x10F96F0", Length = "0xA8")]
			[Token(Token = "0x6000065")]
			 set { } //Length: 168
		}

		[Token(Token = "0x17000021")]
		public Byte[] Salt
		{
			[Address(RVA = "0x10F9798", Offset = "0x10F9798", Length = "0x9C")]
			[Token(Token = "0x6000066")]
			 set { } //Length: 156
		}

		[Address(RVA = "0x10FDF28", Offset = "0x10FDF28", Length = "0x114")]
		[Token(Token = "0x600006C")]
		private static DeriveBytes() { }

		[Address(RVA = "0x10F96E8", Offset = "0x10F96E8", Length = "0x8")]
		[Token(Token = "0x6000062")]
		public DeriveBytes() { }

		[Address(RVA = "0x10FDA48", Offset = "0x10FDA48", Length = "0xB0")]
		[Token(Token = "0x6000067")]
		private void Adjust(Byte[] a, int aOff, Byte[] b) { }

		[Address(RVA = "0x10FDAF8", Offset = "0x10FDAF8", Length = "0x430")]
		[Token(Token = "0x6000068")]
		private Byte[] Derive(Byte[] diversifier, int n) { }

		[Address(RVA = "0x10F98A4", Offset = "0x10F98A4", Length = "0x70")]
		[Token(Token = "0x600006A")]
		public Byte[] DeriveIV(int size) { }

		[Address(RVA = "0x10F9834", Offset = "0x10F9834", Length = "0x70")]
		[Token(Token = "0x6000069")]
		public Byte[] DeriveKey(int size) { }

		[Address(RVA = "0x10FAF5C", Offset = "0x10FAF5C", Length = "0x70")]
		[Token(Token = "0x600006B")]
		public Byte[] DeriveMAC(int size) { }

		[Address(RVA = "0x10FDA38", Offset = "0x10FDA38", Length = "0x8")]
		[Token(Token = "0x6000063")]
		public void set_HashName(string value) { }

		[Address(RVA = "0x10FDA40", Offset = "0x10FDA40", Length = "0x8")]
		[Token(Token = "0x6000064")]
		public void set_IterationCount(int value) { }

		[Address(RVA = "0x10F96F0", Offset = "0x10F96F0", Length = "0xA8")]
		[Token(Token = "0x6000065")]
		public void set_Password(Byte[] value) { }

		[Address(RVA = "0x10F9798", Offset = "0x10F9798", Length = "0x9C")]
		[Token(Token = "0x6000066")]
		public void set_Salt(Byte[] value) { }

	}

	[Token(Token = "0x4000025")]
	private static int password_max_length; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400001B")]
	private Byte[] _password; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400001C")]
	private ArrayList _keyBags; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400001D")]
	private ArrayList _secretBags; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400001E")]
	private X509CertificateCollection _certs; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400001F")]
	private bool _keyBagsChanged; //Field offset: 0x30
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x4000020")]
	private bool _secretBagsChanged; //Field offset: 0x31
	[FieldOffset(Offset = "0x32")]
	[Token(Token = "0x4000021")]
	private bool _certsChanged; //Field offset: 0x32
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000022")]
	private int _iterations; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000023")]
	private ArrayList _safeBags; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000024")]
	private RandomNumberGenerator _rng; //Field offset: 0x40

	[Token(Token = "0x1700001B")]
	public X509CertificateCollection Certificates
	{
		[Address(RVA = "0x10F8D28", Offset = "0x10F8D28", Length = "0x400")]
		[Token(Token = "0x600004D")]
		 get { } //Length: 1024
	}

	[Token(Token = "0x17000019")]
	public int IterationCount
	{
		[Address(RVA = "0x10F84C8", Offset = "0x10F84C8", Length = "0x8")]
		[Token(Token = "0x600004A")]
		 get { } //Length: 8
		[Address(RVA = "0x10F84D0", Offset = "0x10F84D0", Length = "0x8")]
		[Token(Token = "0x600004B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	public ArrayList Keys
	{
		[Address(RVA = "0x10F84D8", Offset = "0x10F84D8", Length = "0x6B0")]
		[Token(Token = "0x600004C")]
		 get { } //Length: 1712
	}

	[Token(Token = "0x1700001D")]
	public static int MaximumPasswordLength
	{
		[Address(RVA = "0x10FD994", Offset = "0x10FD994", Length = "0x58")]
		[Token(Token = "0x6000060")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000018")]
	public string Password
	{
		[Address(RVA = "0x10F72D0", Offset = "0x10F72D0", Length = "0x1BC")]
		[Token(Token = "0x6000049")]
		 set { } //Length: 444
	}

	[Token(Token = "0x1700001C")]
	internal RandomNumberGenerator RNG
	{
		[Address(RVA = "0x10F9128", Offset = "0x10F9128", Length = "0x20")]
		[Token(Token = "0x600004E")]
		internal get { } //Length: 32
	}

	[Address(RVA = "0x10FD9EC", Offset = "0x10FD9EC", Length = "0x4C")]
	[Token(Token = "0x6000061")]
	private static PKCS12() { }

	[Address(RVA = "0x10F7B0C", Offset = "0x10F7B0C", Length = "0x38")]
	[Token(Token = "0x6000046")]
	public PKCS12(Byte[] data, string password) { }

	[Address(RVA = "0x10F71C4", Offset = "0x10F71C4", Length = "0xD8")]
	[Token(Token = "0x6000044")]
	public PKCS12() { }

	[Address(RVA = "0x10F729C", Offset = "0x10F729C", Length = "0x34")]
	[Token(Token = "0x6000045")]
	public PKCS12(Byte[] data) { }

	[Address(RVA = "0x10FD188", Offset = "0x10FD188", Length = "0x248")]
	[Token(Token = "0x600005C")]
	public void AddCertificate(X509Certificate cert, IDictionary attributes) { }

	[Address(RVA = "0x10FCE98", Offset = "0x10FCE98", Length = "0x8")]
	[Token(Token = "0x600005B")]
	public void AddCertificate(X509Certificate cert) { }

	[Address(RVA = "0x10FA1D8", Offset = "0x10FA1D8", Length = "0x258")]
	[Token(Token = "0x6000055")]
	private void AddPrivateKey(PrivateKeyInfo pki) { }

	[Address(RVA = "0x10FA430", Offset = "0x10FA430", Length = "0xB2C")]
	[Token(Token = "0x6000057")]
	private ASN1 CertificateSafeBag(X509Certificate x509, IDictionary attributes) { }

	[Address(RVA = "0x10FD8CC", Offset = "0x10FD8CC", Length = "0xC8")]
	[Token(Token = "0x600005F")]
	public override object Clone() { }

	[Address(RVA = "0x10F7C98", Offset = "0x10F7C98", Length = "0x68")]
	[Token(Token = "0x600004F")]
	private bool Compare(Byte[] expected, Byte[] actual) { }

	[Address(RVA = "0x10F748C", Offset = "0x10F748C", Length = "0x680")]
	[Token(Token = "0x6000047")]
	private void Decode(Byte[] data) { }

	[Address(RVA = "0x10F8B88", Offset = "0x10F8B88", Length = "0x1A0")]
	[Token(Token = "0x6000051")]
	public Byte[] Decrypt(string algorithmOid, Byte[] salt, int iterationCount, Byte[] encryptedData) { }

	[Address(RVA = "0x10F8398", Offset = "0x10F8398", Length = "0x90")]
	[Token(Token = "0x6000052")]
	public Byte[] Decrypt(EncryptedData ed) { }

	[Address(RVA = "0x10F9914", Offset = "0x10F9914", Length = "0x200")]
	[Token(Token = "0x6000053")]
	public Byte[] Encrypt(string algorithmOid, Byte[] salt, int iterationCount, Byte[] data) { }

	[Address(RVA = "0x10FCEA0", Offset = "0x10FCEA0", Length = "0x2E8")]
	[Token(Token = "0x600005A")]
	private ContentInfo EncryptedContentInfo(ASN1 safeBags, string algorithmOid) { }

	[Address(RVA = "0x10F8428", Offset = "0x10F8428", Length = "0xA0")]
	[Token(Token = "0x6000048")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x10F8D28", Offset = "0x10F8D28", Length = "0x400")]
	[Token(Token = "0x600004D")]
	public X509CertificateCollection get_Certificates() { }

	[Address(RVA = "0x10F84C8", Offset = "0x10F84C8", Length = "0x8")]
	[Token(Token = "0x600004A")]
	public int get_IterationCount() { }

	[Address(RVA = "0x10F84D8", Offset = "0x10F84D8", Length = "0x6B0")]
	[Token(Token = "0x600004C")]
	public ArrayList get_Keys() { }

	[Address(RVA = "0x10FD994", Offset = "0x10FD994", Length = "0x58")]
	[Token(Token = "0x6000060")]
	public static int get_MaximumPasswordLength() { }

	[Address(RVA = "0x10F9128", Offset = "0x10F9128", Length = "0x20")]
	[Token(Token = "0x600004E")]
	internal RandomNumberGenerator get_RNG() { }

	[Address(RVA = "0x10FAFCC", Offset = "0x10FAFCC", Length = "0x1EC4")]
	[Token(Token = "0x6000059")]
	public Byte[] GetBytes() { }

	[Address(RVA = "0x10F9B14", Offset = "0x10F9B14", Length = "0x254")]
	[Token(Token = "0x6000054")]
	private DSAParameters GetExistingParameters(out bool found) { }

	[Address(RVA = "0x10F9148", Offset = "0x10F9148", Length = "0x5A0")]
	[Token(Token = "0x6000050")]
	private SymmetricAlgorithm GetSymmetricAlgorithm(string algorithmOid, Byte[] salt, int iterationCount) { }

	[Address(RVA = "0x10F7B44", Offset = "0x10F7B44", Length = "0x154")]
	[Token(Token = "0x6000058")]
	private Byte[] MAC(Byte[] password, Byte[] salt, int iterations, Byte[] data) { }

	[Address(RVA = "0x10F7D00", Offset = "0x10F7D00", Length = "0x698")]
	[Token(Token = "0x6000056")]
	private void ReadSafeBag(ASN1 safeBag) { }

	[Address(RVA = "0x10FCE90", Offset = "0x10FCE90", Length = "0x8")]
	[Token(Token = "0x600005D")]
	public void RemoveCertificate(X509Certificate cert) { }

	[Address(RVA = "0x10FD3D0", Offset = "0x10FD3D0", Length = "0x4FC")]
	[Token(Token = "0x600005E")]
	public void RemoveCertificate(X509Certificate cert, IDictionary attrs) { }

	[Address(RVA = "0x10F84D0", Offset = "0x10F84D0", Length = "0x8")]
	[Token(Token = "0x600004B")]
	public void set_IterationCount(int value) { }

	[Address(RVA = "0x10F72D0", Offset = "0x10F72D0", Length = "0x1BC")]
	[Token(Token = "0x6000049")]
	public void set_Password(string value) { }

}

