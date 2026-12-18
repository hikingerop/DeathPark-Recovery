namespace Unity.Collections.LowLevel.Unsafe;

[BurstCompile]
[Token(Token = "0x200004B")]
internal struct UnsafeParallelHashMapDisposeJob : IJob
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x40000AB")]
	public UnsafeParallelHashMapData* Data; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40000AC")]
	public AllocatorHandle Allocator; //Field offset: 0x8

	[Address(RVA = "0x17AA14C", Offset = "0x17AA14C", Length = "0x10")]
	[Token(Token = "0x6000098")]
	public override void Execute() { }

}

