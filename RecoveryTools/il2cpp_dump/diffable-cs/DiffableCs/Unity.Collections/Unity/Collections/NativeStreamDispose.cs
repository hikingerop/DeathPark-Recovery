namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
[NativeContainer]
[Token(Token = "0x2000032")]
internal struct NativeStreamDispose
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400006E")]
	public UnsafeStream m_StreamData; //Field offset: 0x0

	[Address(RVA = "0x17A9AF0", Offset = "0x17A9AF0", Length = "0x10")]
	[Token(Token = "0x6000065")]
	public void Dispose() { }

}

