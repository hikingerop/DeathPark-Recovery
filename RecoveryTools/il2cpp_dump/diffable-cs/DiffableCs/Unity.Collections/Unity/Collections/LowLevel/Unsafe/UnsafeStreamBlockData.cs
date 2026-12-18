namespace Unity.Collections.LowLevel.Unsafe;

[GenerateTestsForBurstCompatibility]
[Token(Token = "0x2000051")]
internal struct UnsafeStreamBlockData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000BB")]
	internal AllocatorHandle Allocator; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000BC")]
	internal UnsafeStreamBlock** Blocks; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000BD")]
	internal int BlockCount; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40000BE")]
	internal Block Ranges; //Field offset: 0x18
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000BF")]
	internal int RangeCount; //Field offset: 0x38

	[Address(RVA = "0x17AA15C", Offset = "0x17AA15C", Length = "0x1C")]
	[Token(Token = "0x600009C")]
	internal void Free(UnsafeStreamBlock* oldBlock) { }

}

