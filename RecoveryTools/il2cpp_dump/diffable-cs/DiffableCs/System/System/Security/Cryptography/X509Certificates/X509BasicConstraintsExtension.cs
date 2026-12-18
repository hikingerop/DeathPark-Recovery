namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000DD")]
public sealed class X509BasicConstraintsExtension : X509Extension
{
	[Token(Token = "0x4000441")]
	internal const string oid = "2.5.29.19"; //Field offset: 0x0
	[Token(Token = "0x4000442")]
	internal const string friendlyName = "Basic Constraints"; //Field offset: 0x0
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x4000443")]
	private bool _certificateAuthority; //Field offset: 0x21
	[FieldOffset(Offset = "0x22")]
	[Token(Token = "0x4000444")]
	private bool _hasPathLengthConstraint; //Field offset: 0x22
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000445")]
	private int _pathLengthConstraint; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000446")]
	private AsnDecodeStatus _status; //Field offset: 0x28

	[Token(Token = "0x170000CF")]
	public bool CertificateAuthority
	{
		[Address(RVA = "0x17041CC", Offset = "0x17041CC", Length = "0x64")]
		[Token(Token = "0x60004EE")]
		 get { } //Length: 100
	}

	[Token(Token = "0x170000D0")]
	public bool HasPathLengthConstraint
	{
		[Address(RVA = "0x1704230", Offset = "0x1704230", Length = "0x64")]
		[Token(Token = "0x60004EF")]
		 get { } //Length: 100
	}

	[Token(Token = "0x170000D1")]
	public int PathLengthConstraint
	{
		[Address(RVA = "0x1704294", Offset = "0x1704294", Length = "0x64")]
		[Token(Token = "0x60004F0")]
		 get { } //Length: 100
	}

	[Address(RVA = "0x1703CC4", Offset = "0x1703CC4", Length = "0xA0")]
	[Token(Token = "0x60004EB")]
	public X509BasicConstraintsExtension() { }

	[Address(RVA = "0x17026D8", Offset = "0x17026D8", Length = "0xD4")]
	[Token(Token = "0x60004EC")]
	public X509BasicConstraintsExtension(AsnEncodedData encodedBasicConstraints, bool critical) { }

	[Address(RVA = "0x1703F3C", Offset = "0x1703F3C", Length = "0x134")]
	[Token(Token = "0x60004ED")]
	public X509BasicConstraintsExtension(bool certificateAuthority, bool hasPathLengthConstraint, int pathLengthConstraint, bool critical) { }

	[Address(RVA = "0x17042F8", Offset = "0x17042F8", Length = "0x1C8")]
	[Token(Token = "0x60004F1")]
	public virtual void CopyFrom(AsnEncodedData asnEncodedData) { }

	[Address(RVA = "0x1703D6C", Offset = "0x1703D6C", Length = "0x1D0")]
	[Token(Token = "0x60004F2")]
	internal AsnDecodeStatus Decode(Byte[] extension) { }

	[Address(RVA = "0x1704070", Offset = "0x1704070", Length = "0x15C")]
	[Token(Token = "0x60004F3")]
	internal Byte[] Encode() { }

	[Address(RVA = "0x17041CC", Offset = "0x17041CC", Length = "0x64")]
	[Token(Token = "0x60004EE")]
	public bool get_CertificateAuthority() { }

	[Address(RVA = "0x1704230", Offset = "0x1704230", Length = "0x64")]
	[Token(Token = "0x60004EF")]
	public bool get_HasPathLengthConstraint() { }

	[Address(RVA = "0x1704294", Offset = "0x1704294", Length = "0x64")]
	[Token(Token = "0x60004F0")]
	public int get_PathLengthConstraint() { }

	[Address(RVA = "0x17044C0", Offset = "0x17044C0", Length = "0x25C")]
	[Token(Token = "0x60004F4")]
	internal virtual string ToString(bool multiLine) { }

}

