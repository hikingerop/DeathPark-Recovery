namespace System.Runtime.Remoting.Messaging;

[ComVisible(True)]
[Token(Token = "0x2000391")]
public interface IMessageSink
{

	[Token(Token = "0x6001C23")]
	public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink) { }

	[Token(Token = "0x6001C22")]
	public IMessage SyncProcessMessage(IMessage msg) { }

}

