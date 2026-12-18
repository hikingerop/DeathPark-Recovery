namespace Unity.Profiling.LowLevel.Unsafe;

[IsReadOnly]
[Token(Token = "0x200002D")]
[UsedByNativeCode]
public struct ProfilerRecorderDescription
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000084")]
	private readonly ProfilerCategory category; //Field offset: 0x0
	[FieldOffset(Offset = "0x2")]
	[Token(Token = "0x4000085")]
	private readonly MarkerFlags flags; //Field offset: 0x2
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000086")]
	private readonly ProfilerMarkerDataType dataType; //Field offset: 0x4
	[FieldOffset(Offset = "0x5")]
	[Token(Token = "0x4000087")]
	private readonly ProfilerMarkerDataUnit unitType; //Field offset: 0x5
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000088")]
	private readonly int reserved0; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x4000089")]
	private readonly int nameUtf8Len; //Field offset: 0xC
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400008A")]
	private readonly Byte* nameUtf8; //Field offset: 0x10

	[Token(Token = "0x17000012")]
	public MarkerFlags Flags
	{
		[Address(RVA = "0x19EEC7C", Offset = "0x19EEC7C", Length = "0x8")]
		[Token(Token = "0x6000076")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x19EEC7C", Offset = "0x19EEC7C", Length = "0x8")]
	[Token(Token = "0x6000076")]
	public MarkerFlags get_Flags() { }

}

