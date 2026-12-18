namespace Unity.Collections.LowLevel.Unsafe;

[Extension]
[Token(Token = "0x200006D")]
public static class NativeArrayUnsafeUtility
{

	[Address(RVA = "0xF410AC", Offset = "0xF410AC", Length = "0xC")]
	[Token(Token = "0x600010E")]
	public static NativeArray<T> ConvertExistingDataToNativeArray(Void* dataPointer, int length, Allocator allocator) { }

	[Address(RVA = "0xF410B8", Offset = "0xF410B8", Length = "0x4")]
	[Extension]
	[Token(Token = "0x600010F")]
	public static Void* GetUnsafePtr(NativeArray<T> nativeArray) { }

	[Address(RVA = "0xF410BC", Offset = "0xF410BC", Length = "0x4")]
	[Extension]
	[Token(Token = "0x6000110")]
	public static Void* GetUnsafeReadOnlyPtr(NativeArray<T> nativeArray) { }

}

