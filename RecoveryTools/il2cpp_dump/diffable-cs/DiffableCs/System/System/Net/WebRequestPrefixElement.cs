namespace System.Net;

[Token(Token = "0x20001F9")]
internal class WebRequestPrefixElement
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40007D2")]
	public string Prefix; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40007D3")]
	internal IWebRequestCreate creator; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40007D4")]
	internal Type creatorType; //Field offset: 0x20

	[Token(Token = "0x170002C1")]
	public IWebRequestCreate Creator
	{
		[Address(RVA = "0x175F084", Offset = "0x175F084", Length = "0x1F4")]
		[Token(Token = "0x6000D0E")]
		 get { } //Length: 500
		[Address(RVA = "0x175F278", Offset = "0x175F278", Length = "0x8")]
		[Token(Token = "0x6000D0F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x175F280", Offset = "0x175F280", Length = "0x2C")]
	[Token(Token = "0x6000D10")]
	public WebRequestPrefixElement(string P, IWebRequestCreate C) { }

	[Address(RVA = "0x175F084", Offset = "0x175F084", Length = "0x1F4")]
	[Token(Token = "0x6000D0E")]
	public IWebRequestCreate get_Creator() { }

	[Address(RVA = "0x175F278", Offset = "0x175F278", Length = "0x8")]
	[Token(Token = "0x6000D0F")]
	public void set_Creator(IWebRequestCreate value) { }

}

