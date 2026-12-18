namespace UnityEngine.Bindings;

[IsByRefLike]
[IsReadOnly]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x20001EA")]
[VisibleToOtherModules]
internal struct ManagedSpanWrapper
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006B5")]
	public readonly Void* begin; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40006B6")]
	public readonly int length; //Field offset: 0x8

	[Address(RVA = "0x1A3A8DC", Offset = "0x1A3A8DC", Length = "0xC")]
	[Token(Token = "0x6000D34")]
	public ManagedSpanWrapper(Void* begin, int length) { }

}

