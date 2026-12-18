namespace System.Runtime.Remoting.Contexts;

[ComVisible(True)]
[Token(Token = "0x2000355")]
public interface IContributeObjectSink
{

	[Token(Token = "0x6001B30")]
	public IMessageSink GetObjectSink(MarshalByRefObject obj, IMessageSink nextSink) { }

}

