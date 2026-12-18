namespace System.Xml;

[Token(Token = "0x20000DB")]
public abstract class XmlNameTable
{

	[Address(RVA = "0x165AEA4", Offset = "0x165AEA4", Length = "0x8")]
	[Token(Token = "0x6000B62")]
	protected XmlNameTable() { }

	[Token(Token = "0x6000B60")]
	public abstract string Add(Char[] array, int offset, int length) { }

	[Token(Token = "0x6000B61")]
	public abstract string Add(string array) { }

	[Token(Token = "0x6000B5F")]
	public abstract string Get(string array) { }

}

