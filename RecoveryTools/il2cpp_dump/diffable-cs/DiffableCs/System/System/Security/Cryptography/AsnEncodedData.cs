namespace System.Security.Cryptography;

[Token(Token = "0x20000CE")]
public class AsnEncodedData
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003C4")]
	internal Oid _oid; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003C5")]
	internal Byte[] _raw; //Field offset: 0x18

	[Token(Token = "0x170000C8")]
	public Oid Oid
	{
		[Address(RVA = "0x170170C", Offset = "0x170170C", Length = "0x8")]
		[Token(Token = "0x60004CC")]
		 get { } //Length: 8
		[Address(RVA = "0x17015D0", Offset = "0x17015D0", Length = "0x68")]
		[Token(Token = "0x60004CD")]
		 set { } //Length: 104
	}

	[Token(Token = "0x170000C9")]
	public Byte[] RawData
	{
		[Address(RVA = "0x1701714", Offset = "0x1701714", Length = "0x8")]
		[Token(Token = "0x60004CE")]
		 get { } //Length: 8
		[Address(RVA = "0x17014B0", Offset = "0x17014B0", Length = "0xE4")]
		[Token(Token = "0x60004CF")]
		 set { } //Length: 228
	}

	[Address(RVA = "0x170142C", Offset = "0x170142C", Length = "0x8")]
	[Token(Token = "0x60004C8")]
	protected AsnEncodedData() { }

	[Address(RVA = "0x1701434", Offset = "0x1701434", Length = "0x7C")]
	[Token(Token = "0x60004C9")]
	public AsnEncodedData(string oid, Byte[] rawData) { }

	[Address(RVA = "0x1701594", Offset = "0x1701594", Length = "0x3C")]
	[Token(Token = "0x60004CA")]
	public AsnEncodedData(Oid oid, Byte[] rawData) { }

	[Address(RVA = "0x1701638", Offset = "0x1701638", Length = "0xD4")]
	[Token(Token = "0x60004CB")]
	public AsnEncodedData(AsnEncodedData asnEncodedData) { }

	[Address(RVA = "0x1701B14", Offset = "0x1701B14", Length = "0x104")]
	[Token(Token = "0x60004D4")]
	internal string BasicConstraintsExtension(bool multiLine) { }

	[Address(RVA = "0x170171C", Offset = "0x170171C", Length = "0xF0")]
	[Token(Token = "0x60004D0")]
	public override void CopyFrom(AsnEncodedData asnEncodedData) { }

	[Address(RVA = "0x170184C", Offset = "0x170184C", Length = "0x118")]
	[Token(Token = "0x60004D3")]
	internal string Default(bool multiLine) { }

	[Address(RVA = "0x1701C18", Offset = "0x1701C18", Length = "0x104")]
	[Token(Token = "0x60004D5")]
	internal string EnhancedKeyUsageExtension(bool multiLine) { }

	[Address(RVA = "0x170180C", Offset = "0x170180C", Length = "0x40")]
	[Token(Token = "0x60004D1")]
	public override string Format(bool multiLine) { }

	[Address(RVA = "0x170170C", Offset = "0x170170C", Length = "0x8")]
	[Token(Token = "0x60004CC")]
	public Oid get_Oid() { }

	[Address(RVA = "0x1701714", Offset = "0x1701714", Length = "0x8")]
	[Token(Token = "0x60004CE")]
	public Byte[] get_RawData() { }

	[Address(RVA = "0x1701D1C", Offset = "0x1701D1C", Length = "0x104")]
	[Token(Token = "0x60004D6")]
	internal string KeyUsageExtension(bool multiLine) { }

	[Address(RVA = "0x17022FC", Offset = "0x17022FC", Length = "0x3DC")]
	[Token(Token = "0x60004D9")]
	internal string NetscapeCertType(bool multiLine) { }

	[Address(RVA = "0x17015D0", Offset = "0x17015D0", Length = "0x68")]
	[Token(Token = "0x60004CD")]
	public void set_Oid(Oid value) { }

	[Address(RVA = "0x17014B0", Offset = "0x17014B0", Length = "0xE4")]
	[Token(Token = "0x60004CF")]
	public void set_RawData(Byte[] value) { }

	[Address(RVA = "0x1701F28", Offset = "0x1701F28", Length = "0x3D4")]
	[Token(Token = "0x60004D8")]
	internal string SubjectAltName(bool multiLine) { }

	[Address(RVA = "0x1701E20", Offset = "0x1701E20", Length = "0x108")]
	[Token(Token = "0x60004D7")]
	internal string SubjectKeyIdentifierExtension(bool multiLine) { }

	[Address(RVA = "0x1701964", Offset = "0x1701964", Length = "0x1B0")]
	[Token(Token = "0x60004D2")]
	internal override string ToString(bool multiLine) { }

}

