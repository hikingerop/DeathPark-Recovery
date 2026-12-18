namespace Mono.Security.X509;

[Token(Token = "0x2000018")]
public class X509Store
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000073")]
	private string _storePath; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000074")]
	private X509CertificateCollection _certificates; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000075")]
	private ArrayList _crls; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000076")]
	private bool _crl; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000077")]
	private bool _newFormat; //Field offset: 0x29

	[Token(Token = "0x17000042")]
	public X509CertificateCollection Certificates
	{
		[Address(RVA = "0x1103808", Offset = "0x1103808", Length = "0x28")]
		[Token(Token = "0x60000CA")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000043")]
	public ArrayList Crls
	{
		[Address(RVA = "0x1103A08", Offset = "0x1103A08", Length = "0x88")]
		[Token(Token = "0x60000CB")]
		 get { } //Length: 136
	}

	[Address(RVA = "0x11037C8", Offset = "0x11037C8", Length = "0x40")]
	[Token(Token = "0x60000C9")]
	internal X509Store(string path, bool crl, bool newFormat) { }

	[Address(RVA = "0x1103830", Offset = "0x1103830", Length = "0x1D8")]
	[Token(Token = "0x60000D0")]
	private X509CertificateCollection BuildCertificatesCollection(string storeName) { }

	[Address(RVA = "0x1103A90", Offset = "0x1103A90", Length = "0x1C4")]
	[Token(Token = "0x60000D1")]
	private ArrayList BuildCrlsCollection(string storeName) { }

	[Address(RVA = "0x1103EE8", Offset = "0x1103EE8", Length = "0xDC")]
	[Token(Token = "0x60000CF")]
	private bool CheckStore(string path, bool throwException) { }

	[Address(RVA = "0x1103808", Offset = "0x1103808", Length = "0x28")]
	[Token(Token = "0x60000CA")]
	public X509CertificateCollection get_Certificates() { }

	[Address(RVA = "0x1103A08", Offset = "0x1103A08", Length = "0x88")]
	[Token(Token = "0x60000CB")]
	public ArrayList get_Crls() { }

	[Address(RVA = "0x1103C54", Offset = "0x1103C54", Length = "0x1C4")]
	[Token(Token = "0x60000CC")]
	private Byte[] Load(string filename) { }

	[Address(RVA = "0x1103E18", Offset = "0x1103E18", Length = "0x68")]
	[Token(Token = "0x60000CD")]
	private X509Certificate LoadCertificate(string filename) { }

	[Address(RVA = "0x1103E80", Offset = "0x1103E80", Length = "0x68")]
	[Token(Token = "0x60000CE")]
	private X509Crl LoadCrl(string filename) { }

}

