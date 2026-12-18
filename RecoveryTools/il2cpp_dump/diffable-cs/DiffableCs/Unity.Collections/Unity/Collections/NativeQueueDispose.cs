namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
[NativeContainer]
[Token(Token = "0x2000029")]
internal struct NativeQueueDispose
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000062")]
	public UnsafeQueue<Int32>* m_QueueData; //Field offset: 0x0

	[Address(RVA = "0x17A98D4", Offset = "0x17A98D4", Length = "0x48")]
	[Token(Token = "0x600005A")]
	public void Dispose() { }

}

