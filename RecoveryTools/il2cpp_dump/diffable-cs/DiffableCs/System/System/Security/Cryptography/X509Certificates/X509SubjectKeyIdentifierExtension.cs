namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000F6")]
public sealed class X509SubjectKeyIdentifierExtension : X509Extension
{
	[Token(Token = "0x400048B")]
	internal const string oid = "2.5.29.14"; //Field offset: 0x0
	[Token(Token = "0x400048C")]
	internal const string friendlyName = "Subject Key Identifier"; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400048D")]
	private Byte[] _subjectKeyIdentifier; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400048E")]
	private string _ski; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400048F")]
	private AsnDecodeStatus _status; //Field offset: 0x38

	[Token(Token = "0x1700012F")]
	public string SubjectKeyIdentifier
	{
		[Address(RVA = "0x17119B4", Offset = "0x17119B4", Length = "0x84")]
		[Token(Token = "0x60005FF")]
		 get { } //Length: 132
	}

	[Address(RVA = "0x1710ED0", Offset = "0x1710ED0", Length = "0x9C")]
	[Token(Token = "0x60005F9")]
	public X509SubjectKeyIdentifierExtension() { }

	[Address(RVA = "0x1710F6C", Offset = "0x1710F6C", Length = "0xD0")]
	[Token(Token = "0x60005FA")]
	public X509SubjectKeyIdentifierExtension(AsnEncodedData encodedSubjectKeyIdentifier, bool critical) { }

	[Address(RVA = "0x1711194", Offset = "0x1711194", Length = "0x1A8")]
	[Token(Token = "0x60005FB")]
	public X509SubjectKeyIdentifierExtension(Byte[] subjectKeyIdentifier, bool critical) { }

	[Address(RVA = "0x17113B0", Offset = "0x17113B0", Length = "0x158")]
	[Token(Token = "0x60005FC")]
	public X509SubjectKeyIdentifierExtension(string subjectKeyIdentifier, bool critical) { }

	[Address(RVA = "0x17115F8", Offset = "0x17115F8", Length = "0xC")]
	[Token(Token = "0x60005FD")]
	public X509SubjectKeyIdentifierExtension(PublicKey key, bool critical) { }

	[Address(RVA = "0x1711604", Offset = "0x1711604", Length = "0x3B0")]
	[Token(Token = "0x60005FE")]
	public X509SubjectKeyIdentifierExtension(PublicKey key, X509SubjectKeyIdentifierHashAlgorithm algorithm, bool critical) { }

	[Address(RVA = "0x1711A38", Offset = "0x1711A38", Length = "0x1CC")]
	[Token(Token = "0x6000600")]
	public virtual void CopyFrom(AsnEncodedData asnEncodedData) { }

	[Address(RVA = "0x171103C", Offset = "0x171103C", Length = "0x158")]
	[Token(Token = "0x6000604")]
	internal AsnDecodeStatus Decode(Byte[] extension) { }

	[Address(RVA = "0x171133C", Offset = "0x171133C", Length = "0x74")]
	[Token(Token = "0x6000605")]
	internal Byte[] Encode() { }

	[Address(RVA = "0x1711508", Offset = "0x1711508", Length = "0xF0")]
	[Token(Token = "0x6000603")]
	internal static Byte[] FromHex(string hex) { }

	[Address(RVA = "0x1711C04", Offset = "0x1711C04", Length = "0x3C")]
	[Token(Token = "0x6000601")]
	internal static byte FromHexChar(char c) { }

	[Address(RVA = "0x1711C40", Offset = "0x1711C40", Length = "0x9C")]
	[Token(Token = "0x6000602")]
	internal static byte FromHexChars(char c1, char c2) { }

	[Address(RVA = "0x17119B4", Offset = "0x17119B4", Length = "0x84")]
	[Token(Token = "0x60005FF")]
	public string get_SubjectKeyIdentifier() { }

	[Address(RVA = "0x1711CDC", Offset = "0x1711CDC", Length = "0x234")]
	[Token(Token = "0x6000606")]
	internal virtual string ToString(bool multiLine) { }

}

