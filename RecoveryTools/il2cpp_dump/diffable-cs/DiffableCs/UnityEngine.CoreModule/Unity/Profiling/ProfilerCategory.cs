namespace Unity.Profiling;

[IsReadOnly]
[Token(Token = "0x200001E")]
[UsedByNativeCode]
public struct ProfilerCategory
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000034")]
	private readonly ushort m_CategoryId; //Field offset: 0x0

	[Token(Token = "0x17000007")]
	public string Name
	{
		[Address(RVA = "0x19EE00C", Offset = "0x19EE00C", Length = "0x80")]
		[Token(Token = "0x6000050")]
		 get { } //Length: 128
	}

	[Token(Token = "0x17000008")]
	public static ProfilerCategory Scripts
	{
		[Address(RVA = "0x19EE20C", Offset = "0x19EE20C", Length = "0x8")]
		[Token(Token = "0x6000052")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x19EE004", Offset = "0x19EE004", Length = "0x8")]
	[Token(Token = "0x600004F")]
	internal ProfilerCategory(ushort category) { }

	[Address(RVA = "0x19EE00C", Offset = "0x19EE00C", Length = "0x80")]
	[Token(Token = "0x6000050")]
	public string get_Name() { }

	[Address(RVA = "0x19EE20C", Offset = "0x19EE20C", Length = "0x8")]
	[Token(Token = "0x6000052")]
	public static ProfilerCategory get_Scripts() { }

	[Address(RVA = "0x19EE214", Offset = "0x19EE214", Length = "0x4")]
	[Token(Token = "0x6000053")]
	public static ushort op_Implicit(ProfilerCategory category) { }

	[Address(RVA = "0x19EE208", Offset = "0x19EE208", Length = "0x4")]
	[Token(Token = "0x6000051")]
	public virtual string ToString() { }

}

