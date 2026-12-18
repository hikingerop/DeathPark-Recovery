namespace System.Security.Cryptography.X509Certificates;

[Token(Token = "0x20000F0")]
public class X509Extension : AsnEncodedData
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400047D")]
	private bool _critical; //Field offset: 0x20

	[Token(Token = "0x17000124")]
	public bool Critical
	{
		[Address(RVA = "0x170F93C", Offset = "0x170F93C", Length = "0x8")]
		[Token(Token = "0x60005D1")]
		 get { } //Length: 8
		[Address(RVA = "0x170F944", Offset = "0x170F944", Length = "0x8")]
		[Token(Token = "0x60005D2")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1703D64", Offset = "0x1703D64", Length = "0x8")]
	[Token(Token = "0x60005CF")]
	protected X509Extension() { }

	[Address(RVA = "0x170F918", Offset = "0x170F918", Length = "0x24")]
	[Token(Token = "0x60005D0")]
	public X509Extension(string oid, Byte[] rawData, bool critical) { }

	[Address(RVA = "0x170F94C", Offset = "0x170F94C", Length = "0x120")]
	[Token(Token = "0x60005D3")]
	public virtual void CopyFrom(AsnEncodedData asnEncodedData) { }

	[Address(RVA = "0x170471C", Offset = "0x170471C", Length = "0x110")]
	[Token(Token = "0x60005D4")]
	internal string FormatUnkownData(Byte[] data) { }

	[Address(RVA = "0x170F93C", Offset = "0x170F93C", Length = "0x8")]
	[Token(Token = "0x60005D1")]
	public bool get_Critical() { }

	[Address(RVA = "0x170F944", Offset = "0x170F944", Length = "0x8")]
	[Token(Token = "0x60005D2")]
	public void set_Critical(bool value) { }

}

