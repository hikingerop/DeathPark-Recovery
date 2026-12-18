namespace Unity.Collections;

[BurstCompile]
[GenerateTestsForBurstCompatibility]
[Token(Token = "0x2000027")]
internal struct NativeListDisposeJob : IJob
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000061")]
	internal NativeListDispose Data; //Field offset: 0x0

	[Address(RVA = "0x17A98D0", Offset = "0x17A98D0", Length = "0x4")]
	[Token(Token = "0x6000059")]
	public override void Execute() { }

}

