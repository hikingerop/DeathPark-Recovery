namespace System.Runtime.Remoting.Channels;

[ComVisible(True)]
[Token(Token = "0x2000359")]
public sealed class ChannelServices
{
	[Token(Token = "0x4000DC5")]
	private static ArrayList registeredChannels; //Field offset: 0x0
	[Token(Token = "0x4000DC6")]
	private static ArrayList delayedClientChannels; //Field offset: 0x8
	[Token(Token = "0x4000DC7")]
	private static CrossContextChannel _crossContextSink; //Field offset: 0x10
	[Token(Token = "0x4000DC8")]
	internal static string CrossContextUrl; //Field offset: 0x18
	[Token(Token = "0x4000DC9")]
	private static IList oldStartModeTypes; //Field offset: 0x20

	[Token(Token = "0x170002FB")]
	internal static CrossContextChannel CrossContextChannel
	{
		[Address(RVA = "0x11A5860", Offset = "0x11A5860", Length = "0x58")]
		[Token(Token = "0x6001B35")]
		internal get { } //Length: 88
	}

	[Address(RVA = "0x11A6B38", Offset = "0x11A6B38", Length = "0x16C")]
	[Token(Token = "0x6001B41")]
	private static ChannelServices() { }

	[Address(RVA = "0x11A66D0", Offset = "0x11A66D0", Length = "0x29C")]
	[Token(Token = "0x6001B3D")]
	private static ReturnMessage CheckIncomingMessage(IMessage msg) { }

	[Address(RVA = "0x11A696C", Offset = "0x11A696C", Length = "0x1C4")]
	[Token(Token = "0x6001B3E")]
	internal static IMessage CheckReturnMessage(IMessage callMsg, IMessage retMsg) { }

	[Address(RVA = "0x119A230", Offset = "0x119A230", Length = "0x794")]
	[Token(Token = "0x6001B36")]
	internal static IMessageSink CreateClientChannelSinkChain(string url, object remoteChannelData, out string objectUri) { }

	[Address(RVA = "0x11A58B8", Offset = "0x11A58B8", Length = "0x21C")]
	[Token(Token = "0x6001B37")]
	internal static IMessageSink CreateClientChannelSinkChain(IChannelSender sender, string url, Object[] channelDataArray, out string objectUri) { }

	[Address(RVA = "0x11A633C", Offset = "0x11A633C", Length = "0x2EC")]
	[Token(Token = "0x6001B3B")]
	private static object CreateProvider(ProviderData prov) { }

	[Address(RVA = "0x11A5860", Offset = "0x11A5860", Length = "0x58")]
	[Token(Token = "0x6001B35")]
	internal static CrossContextChannel get_CrossContextChannel() { }

	[Address(RVA = "0x118BB64", Offset = "0x118BB64", Length = "0x488")]
	[Token(Token = "0x6001B40")]
	internal static Object[] GetCurrentChannelInfo() { }

	[Address(RVA = "0x11A6B30", Offset = "0x11A6B30", Length = "0x8")]
	[Token(Token = "0x6001B3F")]
	private static bool IsLocalCall(IMessage callMsg) { }

	[Address(RVA = "0x11A5AD4", Offset = "0x11A5AD4", Length = "0x58")]
	[Obsolete("Use RegisterChannel(IChannel,Boolean)")]
	[Token(Token = "0x6001B38")]
	public static void RegisterChannel(IChannel chnl) { }

	[Address(RVA = "0x11A5B2C", Offset = "0x11A5B2C", Length = "0x810")]
	[Token(Token = "0x6001B39")]
	public static void RegisterChannel(IChannel chnl, bool ensureSecurity) { }

	[Address(RVA = "0x1191560", Offset = "0x1191560", Length = "0xBEC")]
	[Token(Token = "0x6001B3A")]
	internal static void RegisterChannelConfig(ChannelData channel) { }

	[Address(RVA = "0x11A6628", Offset = "0x11A6628", Length = "0xA8")]
	[Token(Token = "0x6001B3C")]
	public static IMessage SyncDispatchMessage(IMessage msg) { }

}

