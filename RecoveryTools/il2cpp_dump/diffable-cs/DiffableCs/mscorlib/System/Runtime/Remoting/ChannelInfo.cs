namespace System.Runtime.Remoting;

[Token(Token = "0x200031B")]
internal class ChannelInfo : IChannelInfo
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000D27")]
	private Object[] channelData; //Field offset: 0x10

	[Token(Token = "0x170002B5")]
	public override Object[] ChannelData
	{
		[Address(RVA = "0x118C094", Offset = "0x118C094", Length = "0x8")]
		[Token(Token = "0x60019C8")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x118BB00", Offset = "0x118BB00", Length = "0x64")]
	[Token(Token = "0x60019C6")]
	public ChannelInfo() { }

	[Address(RVA = "0x118BFEC", Offset = "0x118BFEC", Length = "0xA8")]
	[Token(Token = "0x60019C7")]
	public ChannelInfo(object remoteChannelData) { }

	[Address(RVA = "0x118C094", Offset = "0x118C094", Length = "0x8")]
	[Token(Token = "0x60019C8")]
	public override Object[] get_ChannelData() { }

}

