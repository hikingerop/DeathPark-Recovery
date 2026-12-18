namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
[Token(Token = "0x2000015")]
public static class CollectionHelper
{
	[BurstCompile]
	[Token(Token = "0x2000016")]
	internal struct DummyJob : IJob
	{

		[Address(RVA = "0x17A955C", Offset = "0x17A955C", Length = "0x4")]
		[Token(Token = "0x6000036")]
		public override void Execute() { }

	}


	[Address(RVA = "0x17A9558", Offset = "0x17A9558", Length = "0x4")]
	[Token(Token = "0x6000035")]
	internal static int AssumePositive(int value) { }

	[Address(RVA = "0x17A954C", Offset = "0x17A954C", Length = "0xC")]
	[Token(Token = "0x6000034")]
	internal static bool ShouldDeallocate(AllocatorHandle allocator) { }

}

