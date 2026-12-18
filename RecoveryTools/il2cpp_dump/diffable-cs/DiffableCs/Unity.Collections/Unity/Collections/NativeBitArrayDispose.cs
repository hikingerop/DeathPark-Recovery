namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
[NativeContainer]
[Token(Token = "0x200001E")]
internal struct NativeBitArrayDispose
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000056")]
	public UnsafeBitArray* m_BitArrayData; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000057")]
	public AllocatorHandle m_Allocator; //Field offset: 0x8

	[Address(RVA = "0x17A9778", Offset = "0x17A9778", Length = "0x10")]
	[Token(Token = "0x6000044")]
	public void Dispose() { }

}

