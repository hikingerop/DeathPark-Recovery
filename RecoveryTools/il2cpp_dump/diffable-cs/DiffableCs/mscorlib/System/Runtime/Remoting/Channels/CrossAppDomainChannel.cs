namespace System.Runtime.Remoting.Channels;

[Token(Token = "0x200035B")]
internal class CrossAppDomainChannel : IChannel, IChannelSender, IChannelReceiver
{
	[Token(Token = "0x4000DCD")]
	private static object s_lock; //Field offset: 0x0

	[Token(Token = "0x17000300")]
	public override object ChannelData
	{
		[Address(RVA = "0x11A6D04", Offset = "0x11A6D04", Length = "0x64")]
		[Token(Token = "0x6001B48")]
		 get { } //Length: 100
	}

	[Token(Token = "0x170002FE")]
	public override string ChannelName
	{
		[Address(RVA = "0x11A6CBC", Offset = "0x11A6CBC", Length = "0x40")]
		[Token(Token = "0x6001B46")]
		 get { } //Length: 64
	}

	[Token(Token = "0x170002FF")]
	public override int ChannelPriority
	{
		[Address(RVA = "0x11A6CFC", Offset = "0x11A6CFC", Length = "0x8")]
		[Token(Token = "0x6001B47")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x11A7170", Offset = "0x11A7170", Length = "0x70")]
	[Token(Token = "0x6001B4C")]
	private static CrossAppDomainChannel() { }

	[Address(RVA = "0x11A6CB4", Offset = "0x11A6CB4", Length = "0x8")]
	[Token(Token = "0x6001B4B")]
	public CrossAppDomainChannel() { }

	[Address(RVA = "0x11A6D6C", Offset = "0x11A6D6C", Length = "0x178")]
	[Token(Token = "0x6001B4A")]
	public override IMessageSink CreateMessageSink(string url, object data, out string uri) { }

	[Address(RVA = "0x11A6D04", Offset = "0x11A6D04", Length = "0x64")]
	[Token(Token = "0x6001B48")]
	public override object get_ChannelData() { }

	[Address(RVA = "0x11A6CBC", Offset = "0x11A6CBC", Length = "0x40")]
	[Token(Token = "0x6001B46")]
	public override string get_ChannelName() { }

	[Address(RVA = "0x11A6CFC", Offset = "0x11A6CFC", Length = "0x8")]
	[Token(Token = "0x6001B47")]
	public override int get_ChannelPriority() { }

	[Address(RVA = "0x119B178", Offset = "0x119B178", Length = "0x13C")]
	[Token(Token = "0x6001B45")]
	internal static void RegisterCrossAppDomainChannel() { }

	[Address(RVA = "0x11A6D68", Offset = "0x11A6D68", Length = "0x4")]
	[Token(Token = "0x6001B49")]
	public override void StartListening(object data) { }

}

