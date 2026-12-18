namespace System.Runtime.Remoting.Contexts;

[ComVisible(True)]
[Token(Token = "0x2000356")]
public interface IContributeServerContextSink
{

	[Token(Token = "0x6001B31")]
	public IMessageSink GetServerContextSink(IMessageSink nextSink) { }

}

