namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000525")]
internal class Entry
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400112C")]
	public EntryType type; //Field offset: 0x10
	[FieldOffset(Offset = "0x12")]
	[Token(Token = "0x400112D")]
	public EntryFlags flags; //Field offset: 0x12
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400112E")]
	public NativeSlice<Vertex> vertices; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400112F")]
	public NativeSlice<UInt16> indices; //Field offset: 0x28
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4001130")]
	public Texture texture; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4001131")]
	public float textScale; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4001132")]
	public float fontSharpness; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001133")]
	public VectorImage gradientsOwner; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001134")]
	public Material material; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001135")]
	public Action immediateCallback; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4001136")]
	public Entry nextSibling; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4001137")]
	public Entry firstChild; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4001138")]
	public Entry lastChild; //Field offset: 0x70

	[Address(RVA = "0x1BCCD10", Offset = "0x1BCCD10", Length = "0x8")]
	[Token(Token = "0x60024D1")]
	public Entry() { }

	[Address(RVA = "0x1BCCCF4", Offset = "0x1BCCCF4", Length = "0x1C")]
	[Token(Token = "0x60024D0")]
	public void Reset() { }

}

