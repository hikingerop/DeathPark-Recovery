namespace Mono.Security.X509;

[Token(Token = "0x200000E")]
public sealed class X501
{
	[Token(Token = "0x400002D")]
	private static Byte[] countryName; //Field offset: 0x0
	[Token(Token = "0x400002E")]
	private static Byte[] organizationName; //Field offset: 0x8
	[Token(Token = "0x400002F")]
	private static Byte[] organizationalUnitName; //Field offset: 0x10
	[Token(Token = "0x4000030")]
	private static Byte[] commonName; //Field offset: 0x18
	[Token(Token = "0x4000031")]
	private static Byte[] localityName; //Field offset: 0x20
	[Token(Token = "0x4000032")]
	private static Byte[] stateOrProvinceName; //Field offset: 0x28
	[Token(Token = "0x4000033")]
	private static Byte[] streetAddress; //Field offset: 0x30
	[Token(Token = "0x4000034")]
	private static Byte[] serialNumber; //Field offset: 0x38
	[Token(Token = "0x4000035")]
	private static Byte[] domainComponent; //Field offset: 0x40
	[Token(Token = "0x4000036")]
	private static Byte[] userid; //Field offset: 0x48
	[Token(Token = "0x4000037")]
	private static Byte[] email; //Field offset: 0x50
	[Token(Token = "0x4000038")]
	private static Byte[] dnQualifier; //Field offset: 0x58
	[Token(Token = "0x4000039")]
	private static Byte[] title; //Field offset: 0x60
	[Token(Token = "0x400003A")]
	private static Byte[] surname; //Field offset: 0x68
	[Token(Token = "0x400003B")]
	private static Byte[] givenName; //Field offset: 0x70
	[Token(Token = "0x400003C")]
	private static Byte[] initial; //Field offset: 0x78

	[Address(RVA = "0x10FE9CC", Offset = "0x10FE9CC", Length = "0x430")]
	[Token(Token = "0x6000070")]
	private static X501() { }

	[Address(RVA = "0x10FE03C", Offset = "0x10FE03C", Length = "0x7D0")]
	[Token(Token = "0x600006F")]
	private static void AppendEntry(StringBuilder sb, ASN1 entry, bool quotes) { }

	[Address(RVA = "0x10F6F34", Offset = "0x10F6F34", Length = "0x13C")]
	[Token(Token = "0x600006D")]
	public static string ToString(ASN1 seq) { }

	[Address(RVA = "0x10FE80C", Offset = "0x10FE80C", Length = "0x1C0")]
	[Token(Token = "0x600006E")]
	public static string ToString(ASN1 seq, bool reversed, string separator, bool quotes) { }

}

