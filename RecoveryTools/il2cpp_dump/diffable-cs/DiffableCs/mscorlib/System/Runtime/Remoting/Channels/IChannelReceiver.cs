namespace System.Runtime.Remoting.Channels;

[ComVisible(True)]
[Token(Token = "0x2000362")]
public interface IChannelReceiver : IChannel
{

	[Token(Token = "0x17000304")]
	public object ChannelData
	{
		[Token(Token = "0x6001B5E")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6001B5E")]
	public object get_ChannelData() { }

	[Token(Token = "0x6001B5F")]
	public void StartListening(object data) { }

}

