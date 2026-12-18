namespace Unity.Collections;

[BurstCompile]
[Token(Token = "0x200002A")]
internal struct NativeQueueDisposeJob : IJob
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000063")]
	public NativeQueueDispose Data; //Field offset: 0x0

	[Address(RVA = "0x17A991C", Offset = "0x17A991C", Length = "0x4")]
	[Token(Token = "0x600005B")]
	public override void Execute() { }

}

