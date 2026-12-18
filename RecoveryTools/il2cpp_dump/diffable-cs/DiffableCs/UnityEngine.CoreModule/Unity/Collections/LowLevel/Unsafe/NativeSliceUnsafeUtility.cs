namespace Unity.Collections.LowLevel.Unsafe;

[Extension]
[Token(Token = "0x200006E")]
public static class NativeSliceUnsafeUtility
{

	[Address(RVA = "0xF412E8", Offset = "0xF412E8", Length = "0x104")]
	[Token(Token = "0x6000111")]
	public static NativeSlice<T> ConvertExistingDataToNativeSlice(Void* dataPointer, int stride, int length) { }

	[Address(RVA = "0xF413EC", Offset = "0xF413EC", Length = "0x4")]
	[Extension]
	[Token(Token = "0x6000112")]
	public static Void* GetUnsafePtr(NativeSlice<T> nativeSlice) { }

	[Address(RVA = "0xF413F0", Offset = "0xF413F0", Length = "0x4")]
	[Extension]
	[Token(Token = "0x6000113")]
	public static Void* GetUnsafeReadOnlyPtr(NativeSlice<T> nativeSlice) { }

}

