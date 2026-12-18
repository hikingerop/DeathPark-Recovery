namespace UnityEngine.Purchasing.Security;

[Token(Token = "0x2000013")]
internal class RSAKey
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000031")]
	private RSACryptoServiceProvider <rsa>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000021")]
	private RSACryptoServiceProvider rsa
	{
		[Address(RVA = "0x18A3F94", Offset = "0x18A3F94", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600008F")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x18A3600", Offset = "0x18A3600", Length = "0x34")]
	[Token(Token = "0x6000090")]
	public RSAKey(Asn1Node n) { }

	[Address(RVA = "0x18A3F9C", Offset = "0x18A3F9C", Length = "0x29C")]
	[Token(Token = "0x6000091")]
	private RSACryptoServiceProvider ParseNode(Asn1Node n) { }

	[Address(RVA = "0x18A3F94", Offset = "0x18A3F94", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600008F")]
	private void set_rsa(RSACryptoServiceProvider value) { }

	[Address(RVA = "0x18A4238", Offset = "0x18A4238", Length = "0xEC")]
	[Token(Token = "0x6000092")]
	private string ToXML(string modulus, string exponent) { }

}

