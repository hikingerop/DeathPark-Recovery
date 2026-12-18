namespace Unity.Collections;

[GenerateTestsForBurstCompatibility]
[NativeContainer]
[Token(Token = "0x2000020")]
internal struct NativeHashMapDispose
{
	[FieldOffset(Offset = "0x0")]
	[NativeDisableUnsafePtrRestriction]
	[Token(Token = "0x4000059")]
	internal UnsafeHashMap<Int32, Int32>* m_HashMapData; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400005A")]
	internal AllocatorHandle m_Allocator; //Field offset: 0x8

	[Address(RVA = "0x17A983C", Offset = "0x17A983C", Length = "0x48")]
	[Token(Token = "0x6000046")]
	internal void Dispose() { }

}

