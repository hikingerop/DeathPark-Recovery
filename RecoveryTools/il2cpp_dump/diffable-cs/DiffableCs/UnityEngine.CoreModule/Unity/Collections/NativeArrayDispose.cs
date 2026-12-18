namespace Unity.Collections;

[NativeContainer]
[Token(Token = "0x2000054")]
internal struct NativeArrayDispose
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000100")]
	internal Void* m_Buffer; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000101")]
	internal Allocator m_AllocatorLabel; //Field offset: 0x8

	[Address(RVA = "0x19F0514", Offset = "0x19F0514", Length = "0x44")]
	[Token(Token = "0x60000E5")]
	public void Dispose() { }

}

