namespace System.Runtime.Remoting;

[ComVisible(True)]
[Token(Token = "0x2000327")]
public static class RemotingConfiguration
{
	[Token(Token = "0x4000D41")]
	private static string applicationID; //Field offset: 0x0
	[Token(Token = "0x4000D42")]
	private static string applicationName; //Field offset: 0x8
	[Token(Token = "0x4000D43")]
	private static string processGuid; //Field offset: 0x10
	[Token(Token = "0x4000D44")]
	private static bool defaultConfigRead; //Field offset: 0x18
	[Token(Token = "0x4000D45")]
	private static bool defaultDelayedConfigRead; //Field offset: 0x19
	[Token(Token = "0x4000D46")]
	private static CustomErrorsModes _errorMode; //Field offset: 0x1C
	[Token(Token = "0x4000D47")]
	private static Hashtable wellKnownClientEntries; //Field offset: 0x20
	[Token(Token = "0x4000D48")]
	private static Hashtable activatedClientEntries; //Field offset: 0x28
	[Token(Token = "0x4000D49")]
	private static Hashtable wellKnownServiceEntries; //Field offset: 0x30
	[Token(Token = "0x4000D4A")]
	private static Hashtable activatedServiceEntries; //Field offset: 0x38
	[Token(Token = "0x4000D4B")]
	private static Hashtable channelTemplates; //Field offset: 0x40
	[Token(Token = "0x4000D4C")]
	private static Hashtable clientProviderTemplates; //Field offset: 0x48
	[Token(Token = "0x4000D4D")]
	private static Hashtable serverProviderTemplates; //Field offset: 0x50

	[Token(Token = "0x170002CD")]
	public static string ApplicationName
	{
		[Address(RVA = "0x118E608", Offset = "0x118E608", Length = "0x58")]
		[Token(Token = "0x60019FF")]
		 get { } //Length: 88
		[Address(RVA = "0x118E660", Offset = "0x118E660", Length = "0x5C")]
		[Token(Token = "0x6001A00")]
		 set { } //Length: 92
	}

	[Token(Token = "0x170002CE")]
	public static string ProcessId
	{
		[Address(RVA = "0x118E6BC", Offset = "0x118E6BC", Length = "0xA8")]
		[Token(Token = "0x6001A01")]
		 get { } //Length: 168
	}

	[Address(RVA = "0x1192904", Offset = "0x1192904", Length = "0x154")]
	[Token(Token = "0x6001A11")]
	private static RemotingConfiguration() { }

	[Address(RVA = "0x1192638", Offset = "0x1192638", Length = "0x98")]
	[Token(Token = "0x6001A0F")]
	public static bool CustomErrorsEnabled(bool isLocalRequest) { }

	[Address(RVA = "0x118E608", Offset = "0x118E608", Length = "0x58")]
	[Token(Token = "0x60019FF")]
	public static string get_ApplicationName() { }

	[Address(RVA = "0x118E6BC", Offset = "0x118E6BC", Length = "0xA8")]
	[Token(Token = "0x6001A01")]
	public static string get_ProcessId() { }

	[Address(RVA = "0x118EB10", Offset = "0x118EB10", Length = "0x148")]
	[Token(Token = "0x6001A03")]
	public static bool IsActivationAllowed(Type svrType) { }

	[Address(RVA = "0x118EC58", Offset = "0x118EC58", Length = "0x198")]
	[Token(Token = "0x6001A04")]
	public static ActivatedClientTypeEntry IsRemotelyActivatedClientType(Type svrType) { }

	[Address(RVA = "0x118EDF0", Offset = "0x118EDF0", Length = "0x198")]
	[Token(Token = "0x6001A05")]
	public static WellKnownClientTypeEntry IsWellKnownClientType(Type svrType) { }

	[Address(RVA = "0x118E764", Offset = "0x118E764", Length = "0x300")]
	[Token(Token = "0x6001A02")]
	internal static void LoadDefaultDelayedChannels() { }

	[Address(RVA = "0x118EF88", Offset = "0x118EF88", Length = "0x280")]
	[Token(Token = "0x6001A06")]
	public static void RegisterActivatedClientType(ActivatedClientTypeEntry entry) { }

	[Address(RVA = "0x118F20C", Offset = "0x118F20C", Length = "0x148")]
	[Token(Token = "0x6001A07")]
	public static void RegisterActivatedServiceType(ActivatedServiceTypeEntry entry) { }

	[Address(RVA = "0x118F9CC", Offset = "0x118F9CC", Length = "0xBB8")]
	[Token(Token = "0x6001A0D")]
	internal static void RegisterChannels(ArrayList channels, bool onlyDelayed) { }

	[Address(RVA = "0x118F858", Offset = "0x118F858", Length = "0x7C")]
	[Token(Token = "0x6001A0A")]
	internal static void RegisterChannelTemplate(ChannelData channel) { }

	[Address(RVA = "0x118F8D4", Offset = "0x118F8D4", Length = "0x7C")]
	[Token(Token = "0x6001A0B")]
	internal static void RegisterClientProviderTemplate(ProviderData prov) { }

	[Address(RVA = "0x118F950", Offset = "0x118F950", Length = "0x7C")]
	[Token(Token = "0x6001A0C")]
	internal static void RegisterServerProviderTemplate(ProviderData prov) { }

	[Address(RVA = "0x119214C", Offset = "0x119214C", Length = "0x4EC")]
	[Token(Token = "0x6001A0E")]
	internal static void RegisterTypes(ArrayList types) { }

	[Address(RVA = "0x118F354", Offset = "0x118F354", Length = "0x280")]
	[Token(Token = "0x6001A08")]
	public static void RegisterWellKnownClientType(WellKnownClientTypeEntry entry) { }

	[Address(RVA = "0x118F5D4", Offset = "0x118F5D4", Length = "0x18C")]
	[Token(Token = "0x6001A09")]
	public static void RegisterWellKnownServiceType(WellKnownServiceTypeEntry entry) { }

	[Address(RVA = "0x118E660", Offset = "0x118E660", Length = "0x5C")]
	[Token(Token = "0x6001A00")]
	public static void set_ApplicationName(string value) { }

	[Address(RVA = "0x11926D0", Offset = "0x11926D0", Length = "0x234")]
	[Token(Token = "0x6001A10")]
	internal static void SetCustomErrorsMode(string mode) { }

}

