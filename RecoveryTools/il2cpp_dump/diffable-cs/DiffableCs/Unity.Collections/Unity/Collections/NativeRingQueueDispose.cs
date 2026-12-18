namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
[NativeContainer]
[Token(Token = "0x200002D")]
internal struct NativeRingQueueDispose
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000067")]
	public UnsafeRingQueue<Int32>* m_QueueData; //Field offset: 0x0

	[Address(RVA = "0x17A9970", Offset = "0x17A9970", Length = "0x48")]
	[Token(Token = "0x600005E")]
	public void Dispose() { }

}

