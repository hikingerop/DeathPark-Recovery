namespace Mono.Security;

[Token(Token = "0x2000004")]
public static class ASN1Convert
{

	[Address(RVA = "0x10F4CF8", Offset = "0x10F4CF8", Length = "0x16C")]
	[Token(Token = "0x6000014")]
	public static ASN1 FromInt32(int value) { }

	[Address(RVA = "0x10F4E7C", Offset = "0x10F4E7C", Length = "0xDC")]
	[Token(Token = "0x6000015")]
	public static ASN1 FromOid(string oid) { }

	[Address(RVA = "0x10F4F58", Offset = "0x10F4F58", Length = "0x110")]
	[Token(Token = "0x6000016")]
	public static ASN1 FromUnsignedBigInteger(Byte[] big) { }

	[Address(RVA = "0x10F53E0", Offset = "0x10F53E0", Length = "0x568")]
	[Token(Token = "0x6000019")]
	public static DateTime ToDateTime(ASN1 time) { }

	[Address(RVA = "0x10F5068", Offset = "0x10F5068", Length = "0x104")]
	[Token(Token = "0x6000017")]
	public static int ToInt32(ASN1 asn1) { }

	[Address(RVA = "0x10F516C", Offset = "0x10F516C", Length = "0x274")]
	[Token(Token = "0x6000018")]
	public static string ToOid(ASN1 asn1) { }

}

