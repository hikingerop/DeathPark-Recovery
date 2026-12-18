namespace Unity.Collections.LowLevel.Unsafe;

[BurstCompile]
[Token(Token = "0x2000044")]
internal struct UnsafeDisposeJob : IJob
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000095")]
	public Void* Ptr; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000096")]
	public AllocatorHandle Allocator; //Field offset: 0x8

	[Address(RVA = "0x17AA050", Offset = "0x17AA050", Length = "0x60")]
	[Token(Token = "0x6000082")]
	public override void Execute() { }

}

