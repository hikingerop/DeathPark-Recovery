namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x200056D")]
internal class MeshHandle : LinkedPoolItem<MeshHandle>
{
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4001323")]
	internal Alloc allocVerts; //Field offset: 0x18
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4001324")]
	internal Alloc allocIndices; //Field offset: 0x30
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4001325")]
	internal uint triangleCount; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4001326")]
	internal Page allocPage; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4001327")]
	internal uint allocTime; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4001328")]
	internal uint updateAllocID; //Field offset: 0x5C

	[Address(RVA = "0x1BE6620", Offset = "0x1BE6620", Length = "0x48")]
	[Token(Token = "0x6002686")]
	public MeshHandle() { }

}

