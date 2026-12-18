namespace System.Net;

[Token(Token = "0x20001EA")]
public class Authorization
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000774")]
	private string m_Message; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000775")]
	private bool m_Complete; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000776")]
	internal string ModuleAuthenticationType; //Field offset: 0x20

	[Token(Token = "0x170002B2")]
	public bool Complete
	{
		[Address(RVA = "0x175E564", Offset = "0x175E564", Length = "0x8")]
		[Token(Token = "0x6000CEA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002B1")]
	public string Message
	{
		[Address(RVA = "0x175E55C", Offset = "0x175E55C", Length = "0x8")]
		[Token(Token = "0x6000CE9")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x175E424", Offset = "0x175E424", Length = "0x90")]
	[Token(Token = "0x6000CE7")]
	public Authorization(string token) { }

	[Address(RVA = "0x175E4C8", Offset = "0x175E4C8", Length = "0x94")]
	[Token(Token = "0x6000CE8")]
	public Authorization(string token, bool finished) { }

	[Address(RVA = "0x175E564", Offset = "0x175E564", Length = "0x8")]
	[Token(Token = "0x6000CEA")]
	public bool get_Complete() { }

	[Address(RVA = "0x175E55C", Offset = "0x175E55C", Length = "0x8")]
	[Token(Token = "0x6000CE9")]
	public string get_Message() { }

}

