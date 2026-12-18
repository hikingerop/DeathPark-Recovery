namespace Unity.Collections;

[BurstCompile]
[Token(Token = "0x2000033")]
internal struct NativeStreamDisposeJob : IJob
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400006F")]
	public NativeStreamDispose Data; //Field offset: 0x0

	[Address(RVA = "0x17A9B00", Offset = "0x17A9B00", Length = "0x10")]
	[Token(Token = "0x6000066")]
	public override void Execute() { }

}

