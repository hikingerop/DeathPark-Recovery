namespace Mono.Security.X509.Extensions;

[Token(Token = "0x200001C")]
public class BasicConstraintsExtension : X509Extension
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000080")]
	private bool cA; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000081")]
	private int pathLenConstraint; //Field offset: 0x2C

	[Token(Token = "0x1700004B")]
	public bool CertificateAuthority
	{
		[Address(RVA = "0x1104B5C", Offset = "0x1104B5C", Length = "0x8")]
		[Token(Token = "0x60000E2")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1102DE0", Offset = "0x1102DE0", Length = "0x4")]
	[Token(Token = "0x60000DF")]
	public BasicConstraintsExtension(X509Extension extension) { }

	[Address(RVA = "0x1104900", Offset = "0x1104900", Length = "0x134")]
	[Token(Token = "0x60000E0")]
	protected virtual void Decode() { }

	[Address(RVA = "0x1104A34", Offset = "0x1104A34", Length = "0x128")]
	[Token(Token = "0x60000E1")]
	protected virtual void Encode() { }

	[Address(RVA = "0x1104B5C", Offset = "0x1104B5C", Length = "0x8")]
	[Token(Token = "0x60000E2")]
	public bool get_CertificateAuthority() { }

	[Address(RVA = "0x1104B64", Offset = "0x1104B64", Length = "0x1A0")]
	[Token(Token = "0x60000E3")]
	public virtual string ToString() { }

}

