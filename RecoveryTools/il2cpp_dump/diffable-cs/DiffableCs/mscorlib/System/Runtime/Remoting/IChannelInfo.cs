namespace System.Runtime.Remoting;

[ComVisible(True)]
[Token(Token = "0x2000320")]
public interface IChannelInfo
{

	[Token(Token = "0x170002BB")]
	public Object[] ChannelData
	{
		[Token(Token = "0x60019D3")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60019D3")]
	public Object[] get_ChannelData() { }

}

