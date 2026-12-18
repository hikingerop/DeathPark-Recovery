namespace Unity.Collections;

[BurstCompile]
[Token(Token = "0x200002E")]
internal struct NativeRingQueueDisposeJob : IJob
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000068")]
	public NativeRingQueueDispose Data; //Field offset: 0x0

	[Address(RVA = "0x17A99B8", Offset = "0x17A99B8", Length = "0x4")]
	[Token(Token = "0x600005F")]
	public override void Execute() { }

}

