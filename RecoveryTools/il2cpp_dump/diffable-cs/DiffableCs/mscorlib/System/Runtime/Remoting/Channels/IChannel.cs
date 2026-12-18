namespace System.Runtime.Remoting.Channels;

[ComVisible(True)]
[Token(Token = "0x2000360")]
public interface IChannel
{

	[Token(Token = "0x17000302")]
	public string ChannelName
	{
		[Token(Token = "0x6001B5C")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000303")]
	public int ChannelPriority
	{
		[Token(Token = "0x6001B5D")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6001B5C")]
	public string get_ChannelName() { }

	[Token(Token = "0x6001B5D")]
	public int get_ChannelPriority() { }

}

