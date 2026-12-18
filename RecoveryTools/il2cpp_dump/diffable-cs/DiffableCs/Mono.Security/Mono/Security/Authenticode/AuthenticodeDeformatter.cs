namespace Mono.Security.Authenticode;

[Token(Token = "0x2000041")]
public class AuthenticodeDeformatter : AuthenticodeBase
{
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000230")]
	private string filename; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000231")]
	private Byte[] rawdata; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000232")]
	private Byte[] hash; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000233")]
	private X509CertificateCollection coll; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000234")]
	private ASN1 signedHash; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000235")]
	private DateTime timestamp; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000236")]
	private X509Certificate signingCertificate; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000237")]
	private int reason; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x4000238")]
	private bool trustedRoot; //Field offset: 0x7C
	[FieldOffset(Offset = "0x7D")]
	[Token(Token = "0x4000239")]
	private bool trustedTimestampRoot; //Field offset: 0x7D
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400023A")]
	private Byte[] entry; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x400023B")]
	private X509Chain signerChain; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400023C")]
	private X509Chain timestampChain; //Field offset: 0x90

	[Token(Token = "0x17000081")]
	public Byte[] RawData
	{
		[Address(RVA = "0x110F81C", Offset = "0x110F81C", Length = "0xD0")]
		[Token(Token = "0x60001AA")]
		 set { } //Length: 208
	}

	[Token(Token = "0x17000082")]
	public X509Certificate SigningCertificate
	{
		[Address(RVA = "0x110FC80", Offset = "0x110FC80", Length = "0x8")]
		[Token(Token = "0x60001AB")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x110F774", Offset = "0x110F774", Length = "0x80")]
	[Token(Token = "0x60001A8")]
	public AuthenticodeDeformatter() { }

	[Address(RVA = "0x110F7F4", Offset = "0x110F7F4", Length = "0x28")]
	[Token(Token = "0x60001A9")]
	public AuthenticodeDeformatter(Byte[] rawData) { }

	[Address(RVA = "0x110F990", Offset = "0x110F990", Length = "0x2F0")]
	[Token(Token = "0x60001AC")]
	private bool CheckSignature() { }

	[Address(RVA = "0x1110634", Offset = "0x1110634", Length = "0x104")]
	[Token(Token = "0x60001AD")]
	private bool CompareIssuerSerial(string issuer, Byte[] serial, X509Certificate x509) { }

	[Address(RVA = "0x110FC80", Offset = "0x110FC80", Length = "0x8")]
	[Token(Token = "0x60001AB")]
	public X509Certificate get_SigningCertificate() { }

	[Address(RVA = "0x110F8EC", Offset = "0x110F8EC", Length = "0xA4")]
	[Token(Token = "0x60001B0")]
	private void Reset() { }

	[Address(RVA = "0x110F81C", Offset = "0x110F81C", Length = "0xD0")]
	[Token(Token = "0x60001AA")]
	public void set_RawData(Byte[] value) { }

	[Address(RVA = "0x1110738", Offset = "0x1110738", Length = "0x960")]
	[Token(Token = "0x60001AF")]
	private bool VerifyCounterSignature(SignerInfo cs, Byte[] signature) { }

	[Address(RVA = "0x110FC88", Offset = "0x110FC88", Length = "0x9AC")]
	[Token(Token = "0x60001AE")]
	private bool VerifySignature(SignedData sd, Byte[] calculatedMessageDigest, HashAlgorithm ha) { }

}

