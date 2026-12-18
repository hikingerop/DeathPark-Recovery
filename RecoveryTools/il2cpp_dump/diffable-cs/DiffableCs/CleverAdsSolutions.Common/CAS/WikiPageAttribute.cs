namespace CAS;

[Token(Token = "0x200001A")]
public class WikiPageAttribute : Attribute
{

	[Address(RVA = "0xEBEE98", Offset = "0xEBEE98", Length = "0x8")]
	[Token(Token = "0x600003C")]
	public WikiPageAttribute(string url) { }

}

