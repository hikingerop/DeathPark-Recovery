namespace Unity.Collections;

[BurstCompile]
[Token(Token = "0x200003D")]
internal struct UnsafeQueueDisposeJob : IJob
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000083")]
	public UnsafeQueueDispose Data; //Field offset: 0x0

	[Address(RVA = "0x17A9F98", Offset = "0x17A9F98", Length = "0x10")]
	[Token(Token = "0x6000076")]
	public override void Execute() { }

}

