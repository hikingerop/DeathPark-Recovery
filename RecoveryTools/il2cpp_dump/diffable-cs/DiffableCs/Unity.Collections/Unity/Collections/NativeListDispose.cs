namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
[NativeContainer]
[Token(Token = "0x2000026")]
internal struct NativeListDispose
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000060")]
	public UntypedUnsafeList* m_ListData; //Field offset: 0x0

	[Address(RVA = "0x17A9888", Offset = "0x17A9888", Length = "0x48")]
	[Token(Token = "0x6000058")]
	public void Dispose() { }

}

