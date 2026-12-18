namespace Unity.Profiling;

[DebuggerDisplay("Value = {Value}; Count = {Count}")]
[Token(Token = "0x2000025")]
[UsedByNativeCode]
public struct ProfilerRecorderSample
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400005D")]
	private long value; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400005E")]
	private long count; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400005F")]
	private long refValue; //Field offset: 0x10

	[Token(Token = "0x17000009")]
	public long Count
	{
		[Address(RVA = "0x19EE548", Offset = "0x19EE548", Length = "0x8")]
		[Token(Token = "0x6000059")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x19EE548", Offset = "0x19EE548", Length = "0x8")]
	[Token(Token = "0x6000059")]
	public long get_Count() { }

}

