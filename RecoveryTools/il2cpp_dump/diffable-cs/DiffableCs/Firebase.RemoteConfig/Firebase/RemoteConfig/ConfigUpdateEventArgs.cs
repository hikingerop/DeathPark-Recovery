namespace Firebase.RemoteConfig;

[Token(Token = "0x2000003")]
public sealed class ConfigUpdateEventArgs : EventArgs
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000003")]
	private IEnumerable<String> <UpdatedKeys>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000004")]
	private RemoteConfigError <Error>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000004")]
	public RemoteConfigError Error
	{
		[Address(RVA = "0xEE6938", Offset = "0xEE6938", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000007")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000003")]
	public IEnumerable<String> UpdatedKeys
	{
		[Address(RVA = "0xEE6930", Offset = "0xEE6930", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000006")]
		 set { } //Length: 8
	}

	[Address(RVA = "0xEE6940", Offset = "0xEE6940", Length = "0x58")]
	[Token(Token = "0x6000008")]
	public ConfigUpdateEventArgs() { }

	[Address(RVA = "0xEE6938", Offset = "0xEE6938", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000007")]
	public void set_Error(RemoteConfigError value) { }

	[Address(RVA = "0xEE6930", Offset = "0xEE6930", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000006")]
	public void set_UpdatedKeys(IEnumerable<String> value) { }

}

