namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility]
[Token(Token = "0x2000048")]
internal struct UnsafeParallelHashMapData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000A1")]
	internal Byte* values; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000A2")]
	internal Byte* keys; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000A3")]
	internal Byte* next; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000A4")]
	internal Byte* buckets; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40000A5")]
	internal int keyCapacity; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40000A6")]
	internal int bucketCapacityMask; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000A7")]
	internal int allocatedIndexLength; //Field offset: 0x28

	[Address(RVA = "0x17AA0B0", Offset = "0x17AA0B0", Length = "0x7C")]
	[Token(Token = "0x6000095")]
	internal static void DeallocateHashMap(UnsafeParallelHashMapData* data, AllocatorHandle allocator) { }

}

