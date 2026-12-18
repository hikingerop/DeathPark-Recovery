namespace System.Runtime.Remoting;

[ComVisible(True)]
[Token(Token = "0x2000321")]
public interface IEnvoyInfo
{

	[Token(Token = "0x170002BC")]
	public IMessageSink EnvoySinks
	{
		[Token(Token = "0x60019D4")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60019D4")]
	public IMessageSink get_EnvoySinks() { }

}

