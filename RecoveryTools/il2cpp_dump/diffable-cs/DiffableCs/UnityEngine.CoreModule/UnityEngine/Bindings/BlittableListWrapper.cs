namespace UnityEngine.Bindings;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x20001E8")]
[VisibleToOtherModules]
internal struct BlittableListWrapper
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006B2")]
	private BlittableArrayWrapper arrayWrapper; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40006B3")]
	private int listSize; //Field offset: 0x10

	[Address(RVA = "0x1A44B8C", Offset = "0x1A44B8C", Length = "0xC")]
	[Token(Token = "0x6000D31")]
	public BlittableListWrapper(BlittableArrayWrapper arrayWrapper, int listSize) { }

	[Address(RVA = "0xF03600", Offset = "0xF03600", Length = "0x29C")]
	[Token(Token = "0x6000D32")]
	internal void Unmarshal(List<T> list) { }

}

