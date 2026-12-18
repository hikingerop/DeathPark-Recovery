namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility]
[NativeContainer]
[Token(Token = "0x2000049")]
internal struct UnsafeParallelHashMapDataDispose
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x40000A8")]
	internal UnsafeParallelHashMapData* m_Buffer; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000A9")]
	internal AllocatorHandle m_AllocatorLabel; //Field offset: 0x8

	[Address(RVA = "0x17AA12C", Offset = "0x17AA12C", Length = "0x10")]
	[Token(Token = "0x6000096")]
	public void Dispose() { }

}

