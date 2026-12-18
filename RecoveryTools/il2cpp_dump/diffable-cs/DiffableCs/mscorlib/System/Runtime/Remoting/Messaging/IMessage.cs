namespace System.Runtime.Remoting.Messaging;

[ComVisible(True)]
[Token(Token = "0x200038F")]
public interface IMessage
{

	[Token(Token = "0x1700034B")]
	public IDictionary Properties
	{
		[Token(Token = "0x6001C21")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6001C21")]
	public IDictionary get_Properties() { }

}

