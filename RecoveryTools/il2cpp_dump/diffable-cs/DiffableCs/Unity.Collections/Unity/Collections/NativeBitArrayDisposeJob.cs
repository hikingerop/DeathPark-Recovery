namespace Unity.Collections;

[BurstCompile]
[Token(Token = "0x200001F")]
internal struct NativeBitArrayDisposeJob : IJob
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000058")]
	public NativeBitArrayDispose Data; //Field offset: 0x0

	[Address(RVA = "0x17A982C", Offset = "0x17A982C", Length = "0x10")]
	[Token(Token = "0x6000045")]
	public override void Execute() { }

}

