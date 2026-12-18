namespace Unity.Collections;

[NativeContainer]
[Token(Token = "0x200002B")]
internal struct NativeReferenceDispose
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000064")]
	internal Void* m_Data; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000065")]
	internal AllocatorHandle m_AllocatorLabel; //Field offset: 0x8

	[Address(RVA = "0x17A9920", Offset = "0x17A9920", Length = "0x28")]
	[Token(Token = "0x600005C")]
	public void Dispose() { }

}

