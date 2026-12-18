namespace System.Runtime.Remoting.Contexts;

[ComVisible(True)]
[Token(Token = "0x2000354")]
public interface IContributeEnvoySink
{

	[Token(Token = "0x6001B2F")]
	public IMessageSink GetEnvoySink(MarshalByRefObject obj, IMessageSink nextSink) { }

}

