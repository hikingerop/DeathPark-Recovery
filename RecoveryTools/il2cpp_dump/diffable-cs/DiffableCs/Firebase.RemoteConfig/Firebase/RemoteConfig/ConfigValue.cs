namespace Firebase.RemoteConfig;

[Token(Token = "0x2000004")]
public struct ConfigValue
{
	[Token(Token = "0x4000005")]
	internal static Regex booleanTruePattern; //Field offset: 0x0
	[Token(Token = "0x4000006")]
	internal static Regex booleanFalsePattern; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000007")]
	private Byte[] <Data>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000008")]
	private ValueSource <Source>k__BackingField; //Field offset: 0x8

	[Token(Token = "0x17000005")]
	public bool BooleanValue
	{
		[Address(RVA = "0xEE6A04", Offset = "0xEE6A04", Length = "0x110")]
		[Token(Token = "0x600000A")]
		 get { } //Length: 272
	}

	[Token(Token = "0x17000007")]
	internal Byte[] Data
	{
		[Address(RVA = "0xEE6B90", Offset = "0xEE6B90", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x600000C")]
		internal get { } //Length: 8
		[Address(RVA = "0xEE6B98", Offset = "0xEE6B98", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000008")]
	internal ValueSource Source
	{
		[Address(RVA = "0xEE6BA0", Offset = "0xEE6BA0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600000E")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000006")]
	public string StringValue
	{
		[Address(RVA = "0xEE6B14", Offset = "0xEE6B14", Length = "0x7C")]
		[Token(Token = "0x600000B")]
		 get { } //Length: 124
	}

	[Address(RVA = "0xEE6BA8", Offset = "0xEE6BA8", Length = "0xD0")]
	[Token(Token = "0x600000F")]
	private static ConfigValue() { }

	[Address(RVA = "0xEE6998", Offset = "0xEE6998", Length = "0x6C")]
	[Token(Token = "0x6000009")]
	internal ConfigValue(Byte[] data, ValueSource source) { }

	[Address(RVA = "0xEE6A04", Offset = "0xEE6A04", Length = "0x110")]
	[Token(Token = "0x600000A")]
	public bool get_BooleanValue() { }

	[Address(RVA = "0xEE6B90", Offset = "0xEE6B90", Length = "0x8")]
	[CompilerGenerated]
	[IsReadOnly]
	[Token(Token = "0x600000C")]
	internal Byte[] get_Data() { }

	[Address(RVA = "0xEE6B14", Offset = "0xEE6B14", Length = "0x7C")]
	[Token(Token = "0x600000B")]
	public string get_StringValue() { }

	[Address(RVA = "0xEE6B98", Offset = "0xEE6B98", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000D")]
	internal void set_Data(Byte[] value) { }

	[Address(RVA = "0xEE6BA0", Offset = "0xEE6BA0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600000E")]
	internal void set_Source(ValueSource value) { }

}

