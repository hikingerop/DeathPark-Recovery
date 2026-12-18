namespace System.Runtime.Remoting.Contexts;

[ComVisible(True)]
[Token(Token = "0x2000352")]
public interface IContributeClientContextSink
{

	[Token(Token = "0x6001B2D")]
	public IMessageSink GetClientContextSink(IMessageSink nextSink) { }

}

