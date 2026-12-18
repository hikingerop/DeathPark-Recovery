namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
[Token(Token = "0x200003C")]
internal struct UnsafeQueueDispose
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000081")]
	internal UnsafeQueueData* m_Buffer; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000082")]
	internal AllocatorHandle m_AllocatorLabel; //Field offset: 0x8

	[Address(RVA = "0x17A9F88", Offset = "0x17A9F88", Length = "0x10")]
	[Token(Token = "0x6000075")]
	public void Dispose() { }

}

