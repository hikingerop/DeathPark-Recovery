namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000F4")]
public sealed class X509KeyUsageExtension : X509Extension
{
	[Token(Token = "0x4000481")]
	internal const string oid = "2.5.29.15"; //Field offset: 0x0
	[Token(Token = "0x4000482")]
	internal const string friendlyName = "Key Usage"; //Field offset: 0x0
	[Token(Token = "0x4000483")]
	internal const X509KeyUsageFlags all = 33023; //Field offset: 0x0
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000484")]
	private X509KeyUsageFlags _keyUsages; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000485")]
	private AsnDecodeStatus _status; //Field offset: 0x28

	[Token(Token = "0x1700012B")]
	public X509KeyUsageFlags KeyUsages
	{
		[Address(RVA = "0x17082B0", Offset = "0x17082B0", Length = "0x64")]
		[Token(Token = "0x60005EC")]
		 get { } //Length: 100
	}

	[Address(RVA = "0x17067B0", Offset = "0x17067B0", Length = "0xA0")]
	[Token(Token = "0x60005E9")]
	public X509KeyUsageExtension() { }

	[Address(RVA = "0x1702880", Offset = "0x1702880", Length = "0xD4")]
	[Token(Token = "0x60005EA")]
	public X509KeyUsageExtension(AsnEncodedData encodedKeyUsage, bool critical) { }

	[Address(RVA = "0x170FF9C", Offset = "0x170FF9C", Length = "0xD8")]
	[Token(Token = "0x60005EB")]
	public X509KeyUsageExtension(X509KeyUsageFlags keyUsages, bool critical) { }

	[Address(RVA = "0x17101F0", Offset = "0x17101F0", Length = "0x1C8")]
	[Token(Token = "0x60005ED")]
	public virtual void CopyFrom(AsnEncodedData asnEncodedData) { }

	[Address(RVA = "0x170FDEC", Offset = "0x170FDEC", Length = "0x1B0")]
	[Token(Token = "0x60005EF")]
	internal AsnDecodeStatus Decode(Byte[] extension) { }

	[Address(RVA = "0x1710084", Offset = "0x1710084", Length = "0x16C")]
	[Token(Token = "0x60005F0")]
	internal Byte[] Encode() { }

	[Address(RVA = "0x17082B0", Offset = "0x17082B0", Length = "0x64")]
	[Token(Token = "0x60005EC")]
	public X509KeyUsageFlags get_KeyUsages() { }

	[Address(RVA = "0x1710074", Offset = "0x1710074", Length = "0x10")]
	[Token(Token = "0x60005EE")]
	internal X509KeyUsageFlags GetValidFlags(X509KeyUsageFlags flags) { }

	[Address(RVA = "0x17103B8", Offset = "0x17103B8", Length = "0x564")]
	[Token(Token = "0x60005F1")]
	internal virtual string ToString(bool multiLine) { }

}

