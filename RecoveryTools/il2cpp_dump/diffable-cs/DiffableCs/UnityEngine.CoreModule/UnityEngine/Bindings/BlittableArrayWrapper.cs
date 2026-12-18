namespace UnityEngine.Bindings;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
[Token(Token = "0x20001E6")]
[VisibleToOtherModules]
internal struct BlittableArrayWrapper
{
	[Token(Token = "0x20001E7")]
	public enum UpdateFlags
	{
		NoUpdateNeeded = 0,
		SizeChanged = 1,
		DataIsNativePointer = 2,
		DataIsNativeOwnedMemory = 3,
		DataIsEmpty = 4,
		DataIsNull = 5,
	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006A8")]
	internal Void* data; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40006A9")]
	internal int size; //Field offset: 0x8
	[FieldOffset(Offset = "0xC")]
	[Token(Token = "0x40006AA")]
	internal UpdateFlags updateFlags; //Field offset: 0xC

	[Address(RVA = "0x1A44B80", Offset = "0x1A44B80", Length = "0xC")]
	[Token(Token = "0x6000D2F")]
	public BlittableArrayWrapper(Void* data, int size) { }

	[Address(RVA = "0xF033A4", Offset = "0xF033A4", Length = "0x25C")]
	[Token(Token = "0x6000D30")]
	internal void Unmarshal(ref T[] array) { }

}

