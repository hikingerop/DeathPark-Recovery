namespace System.Runtime.Remoting.Channels;

[ComVisible(True)]
[Token(Token = "0x2000363")]
public interface IChannelSender : IChannel
{

	[Token(Token = "0x6001B60")]
	public IMessageSink CreateMessageSink(string url, object remoteChannelData, out string objectURI) { }

}

