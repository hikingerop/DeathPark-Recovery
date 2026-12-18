namespace Mono.Security.Authenticode;

[Token(Token = "0x2000040")]
public class AuthenticodeBase
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000227")]
	private Byte[] fileblock; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000228")]
	private Stream fs; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000229")]
	private int blockNo; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x400022A")]
	private int blockLength; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400022B")]
	private int peOffset; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400022C")]
	private int dirSecurityOffset; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400022D")]
	private int dirSecuritySize; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400022E")]
	private int coffSymbolTableOffset; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400022F")]
	private bool pe64; //Field offset: 0x38

	[Token(Token = "0x17000080")]
	internal int PEOffset
	{
		[Address(RVA = "0x110ED9C", Offset = "0x110ED9C", Length = "0x28")]
		[Token(Token = "0x60001A0")]
		internal get { } //Length: 40
	}

	[Address(RVA = "0x110ED40", Offset = "0x110ED40", Length = "0x5C")]
	[Token(Token = "0x600019F")]
	public AuthenticodeBase() { }

	[Address(RVA = "0x110EF20", Offset = "0x110EF20", Length = "0x2C")]
	[Token(Token = "0x60001A3")]
	internal void Close() { }

	[Address(RVA = "0x110ED9C", Offset = "0x110ED9C", Length = "0x28")]
	[Token(Token = "0x60001A0")]
	internal int get_PEOffset() { }

	[Address(RVA = "0x110F2DC", Offset = "0x110F2DC", Length = "0x498")]
	[Token(Token = "0x60001A7")]
	internal Byte[] GetHash(HashAlgorithm hash) { }

	[Address(RVA = "0x110F20C", Offset = "0x110F20C", Length = "0xD0")]
	[Token(Token = "0x60001A6")]
	internal Byte[] GetSecurityEntry() { }

	[Address(RVA = "0x110EE94", Offset = "0x110EE94", Length = "0x8C")]
	[Token(Token = "0x60001A1")]
	internal void Open(string filename) { }

	[Address(RVA = "0x110EF4C", Offset = "0x110EF4C", Length = "0x84")]
	[Token(Token = "0x60001A2")]
	internal void Open(Byte[] rawdata) { }

	[Address(RVA = "0x110EFD0", Offset = "0x110EFD0", Length = "0x23C")]
	[Token(Token = "0x60001A5")]
	internal int ProcessFirstBlock() { }

	[Address(RVA = "0x110EDC4", Offset = "0x110EDC4", Length = "0xD0")]
	[Token(Token = "0x60001A4")]
	internal void ReadFirstBlock() { }

}

