namespace UnityEngine.Rendering;

[Extension]
[Token(Token = "0x20001A0")]
public static class ArrayExtensions
{

	[Address(RVA = "0xEFD740", Offset = "0xEFD740", Length = "0xB8")]
	[Extension]
	[Token(Token = "0x6000BE7")]
	public static void FillArray(ref NativeArray<T>& array, in T value, int startIndex = 0, int length = -1) { }

	[Address(RVA = "0xEFD7F8", Offset = "0xEFD7F8", Length = "0x90")]
	[Extension]
	[Token(Token = "0x6000BE4")]
	public static void ResizeArray(ref NativeArray<T>& array, int capacity) { }

	[Address(RVA = "0x19413A0", Offset = "0x19413A0", Length = "0xA0")]
	[Extension]
	[Token(Token = "0x6000BE5")]
	public static void ResizeArray(ref TransformAccessArray array, int capacity) { }

	[Address(RVA = "0xEFD888", Offset = "0xEFD888", Length = "0x74")]
	[Token(Token = "0x6000BE6")]
	public static void ResizeArray(ref T[] array, int capacity) { }

}

