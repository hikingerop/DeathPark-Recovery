namespace Mono;

[Token(Token = "0x2000005")]
internal class X509PalImplMono : X509PalImpl
{

	[Address(RVA = "0x1423C2C", Offset = "0x1423C2C", Length = "0x58")]
	[Token(Token = "0x6000016")]
	public X509PalImplMono() { }

	[Address(RVA = "0x1424620", Offset = "0x1424620", Length = "0x4")]
	[Token(Token = "0x6000013")]
	public virtual X509CertificateImpl Import(Byte[] data) { }

	[Address(RVA = "0x1424624", Offset = "0x1424624", Length = "0x4")]
	[Token(Token = "0x6000014")]
	public virtual X509Certificate2Impl Import(Byte[] data, SafePasswordHandle password, X509KeyStorageFlags keyStorageFlags) { }

	[Address(RVA = "0x1424628", Offset = "0x1424628", Length = "0x8")]
	[Token(Token = "0x6000015")]
	public virtual X509Certificate2Impl Import(X509Certificate cert) { }

}

