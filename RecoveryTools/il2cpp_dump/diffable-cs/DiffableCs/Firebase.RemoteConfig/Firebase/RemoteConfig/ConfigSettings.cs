namespace Firebase.RemoteConfig;

[Token(Token = "0x2000002")]
public struct ConfigSettings
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000001")]
	private ulong <FetchTimeoutInMilliseconds>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000002")]
	private ulong <MinimumFetchIntervalInMilliseconds>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x17000001")]
	public ulong FetchTimeoutInMilliseconds
	{
		[Address(RVA = "0xEE65F0", Offset = "0xEE65F0", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000001")]
		 get { } //Length: 8
		[Address(RVA = "0xEE65F8", Offset = "0xEE65F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000002")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000002")]
	public ulong MinimumFetchIntervalInMilliseconds
	{
		[Address(RVA = "0xEE6600", Offset = "0xEE6600", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000003")]
		 get { } //Length: 8
		[Address(RVA = "0xEE6608", Offset = "0xEE6608", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000004")]
		 set { } //Length: 8
	}

	[Address(RVA = "0xEE65F0", Offset = "0xEE65F0", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000001")]
	public ulong get_FetchTimeoutInMilliseconds() { }

	[Address(RVA = "0xEE6600", Offset = "0xEE6600", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x6000003")]
	public ulong get_MinimumFetchIntervalInMilliseconds() { }

	[Address(RVA = "0xEE65F8", Offset = "0xEE65F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000002")]
	public void set_FetchTimeoutInMilliseconds(ulong value) { }

	[Address(RVA = "0xEE6608", Offset = "0xEE6608", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000004")]
	public void set_MinimumFetchIntervalInMilliseconds(ulong value) { }

	[Address(RVA = "0xEE6610", Offset = "0xEE6610", Length = "0x80")]
	[Token(Token = "0x6000005")]
	internal static ConfigSettingsInternal ToInternal(ConfigSettings cs) { }

}

