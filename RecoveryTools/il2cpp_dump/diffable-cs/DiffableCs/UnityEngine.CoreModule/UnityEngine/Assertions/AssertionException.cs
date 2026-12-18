namespace UnityEngine.Assertions;

[Token(Token = "0x20002BD")]
public class AssertionException : Exception
{
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400073B")]
	private string m_UserMessage; //Field offset: 0x90

	[Token(Token = "0x17000265")]
	public virtual string Message
	{
		[Address(RVA = "0x1A4C794", Offset = "0x1A4C794", Length = "0x74")]
		[Token(Token = "0x6000EAA")]
		 get { } //Length: 116
	}

	[Address(RVA = "0x1A4BE40", Offset = "0x1A4BE40", Length = "0x74")]
	[Token(Token = "0x6000EA9")]
	public AssertionException(string message, string userMessage) { }

	[Address(RVA = "0x1A4C794", Offset = "0x1A4C794", Length = "0x74")]
	[Token(Token = "0x6000EAA")]
	public virtual string get_Message() { }

}

