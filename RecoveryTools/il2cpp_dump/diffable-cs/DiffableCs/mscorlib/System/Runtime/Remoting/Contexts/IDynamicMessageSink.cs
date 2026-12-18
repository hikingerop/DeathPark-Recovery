namespace System.Runtime.Remoting.Contexts;

[ComVisible(True)]
[Token(Token = "0x2000357")]
public interface IDynamicMessageSink
{

	[Token(Token = "0x6001B32")]
	public void ProcessMessageFinish(IMessage replyMsg, bool bCliSide, bool bAsync) { }

	[Token(Token = "0x6001B33")]
	public void ProcessMessageStart(IMessage reqMsg, bool bCliSide, bool bAsync) { }

}

