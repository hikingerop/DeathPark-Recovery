namespace Mono.Security.X509;

[Token(Token = "0x2000014")]
public class X509Chain
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000062")]
	private X509CertificateCollection roots; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000063")]
	private X509CertificateCollection certs; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000064")]
	private X509Certificate _root; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000065")]
	private X509CertificateCollection _chain; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000066")]
	private X509ChainStatusFlags _status; //Field offset: 0x30

	[Token(Token = "0x1700003D")]
	public X509CertificateCollection TrustAnchors
	{
		[Address(RVA = "0x1102268", Offset = "0x1102268", Length = "0x7C")]
		[Token(Token = "0x60000B0")]
		 get { } //Length: 124
	}

	[Address(RVA = "0x1102204", Offset = "0x1102204", Length = "0x64")]
	[Token(Token = "0x60000AF")]
	public X509Chain() { }

	[Address(RVA = "0x11023C4", Offset = "0x11023C4", Length = "0x35C")]
	[Token(Token = "0x60000B2")]
	public bool Build(X509Certificate leaf) { }

	[Address(RVA = "0x1102720", Offset = "0x1102720", Length = "0x1A4")]
	[Token(Token = "0x60000B5")]
	private X509Certificate FindCertificateParent(X509Certificate child) { }

	[Address(RVA = "0x11028C4", Offset = "0x11028C4", Length = "0x210")]
	[Token(Token = "0x60000B6")]
	private X509Certificate FindCertificateRoot(X509Certificate potentialRoot) { }

	[Address(RVA = "0x1102268", Offset = "0x1102268", Length = "0x7C")]
	[Token(Token = "0x60000B0")]
	public X509CertificateCollection get_TrustAnchors() { }

	[Address(RVA = "0x1102AD4", Offset = "0x1102AD4", Length = "0x144")]
	[Token(Token = "0x60000B8")]
	private bool IsParent(X509Certificate child, X509Certificate parent) { }

	[Address(RVA = "0x1102D04", Offset = "0x1102D04", Length = "0x2C")]
	[Token(Token = "0x60000B7")]
	private bool IsTrusted(X509Certificate potentialTrusted) { }

	[Address(RVA = "0x1102C18", Offset = "0x1102C18", Length = "0xAC")]
	[Token(Token = "0x60000B4")]
	private bool IsValid(X509Certificate cert) { }

	[Address(RVA = "0x11023B0", Offset = "0x11023B0", Length = "0x14")]
	[Token(Token = "0x60000B1")]
	public void LoadCertificates(X509CertificateCollection collection) { }

	[Address(RVA = "0x1102CC4", Offset = "0x1102CC4", Length = "0x40")]
	[Token(Token = "0x60000B3")]
	public void Reset() { }

}

