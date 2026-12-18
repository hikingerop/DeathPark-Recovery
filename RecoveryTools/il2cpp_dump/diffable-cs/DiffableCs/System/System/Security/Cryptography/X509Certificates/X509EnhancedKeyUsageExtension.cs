namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000EF")]
public sealed class X509EnhancedKeyUsageExtension : X509Extension
{
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400047B")]
	private OidCollection _enhKeyUsage; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400047C")]
	private AsnDecodeStatus _status; //Field offset: 0x30

	[Address(RVA = "0x1706850", Offset = "0x1706850", Length = "0xA0")]
	[Token(Token = "0x60005C8")]
	public X509EnhancedKeyUsageExtension() { }

	[Address(RVA = "0x17027AC", Offset = "0x17027AC", Length = "0xD4")]
	[Token(Token = "0x60005C9")]
	public X509EnhancedKeyUsageExtension(AsnEncodedData encodedEnhancedKeyUsages, bool critical) { }

	[Address(RVA = "0x170F24C", Offset = "0x170F24C", Length = "0x17C")]
	[Token(Token = "0x60005CA")]
	public X509EnhancedKeyUsageExtension(OidCollection enhancedKeyUsages, bool critical) { }

	[Address(RVA = "0x170F484", Offset = "0x170F484", Length = "0x1C8")]
	[Token(Token = "0x60005CB")]
	public virtual void CopyFrom(AsnEncodedData asnEncodedData) { }

	[Address(RVA = "0x170F00C", Offset = "0x170F00C", Length = "0x240")]
	[Token(Token = "0x60005CC")]
	internal AsnDecodeStatus Decode(Byte[] extension) { }

	[Address(RVA = "0x170F3C8", Offset = "0x170F3C8", Length = "0xBC")]
	[Token(Token = "0x60005CD")]
	internal Byte[] Encode() { }

	[Address(RVA = "0x170F64C", Offset = "0x170F64C", Length = "0x2CC")]
	[Token(Token = "0x60005CE")]
	internal virtual string ToString(bool multiLine) { }

}

