namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
[NativeContainer]
[Token(Token = "0x2000034")]
internal struct NativeTextDispose
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000070")]
	public UnsafeText* m_TextData; //Field offset: 0x0

	[Address(RVA = "0x17A9B10", Offset = "0x17A9B10", Length = "0x8")]
	[Token(Token = "0x6000067")]
	public void Dispose() { }

}

