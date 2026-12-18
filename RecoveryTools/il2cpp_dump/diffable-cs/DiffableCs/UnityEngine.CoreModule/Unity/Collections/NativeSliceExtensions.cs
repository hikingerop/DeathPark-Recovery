namespace Unity.Collections;

[Extension]
[Token(Token = "0x2000058")]
public static class NativeSliceExtensions
{

	[Address(RVA = "0xF41208", Offset = "0xF41208", Length = "0x70")]
	[Extension]
	[Token(Token = "0x60000E8")]
	public static NativeSlice<T> Slice(NativeArray<T> thisArray, int start, int length) { }

	[Address(RVA = "0xF41278", Offset = "0xF41278", Length = "0x70")]
	[Extension]
	[Token(Token = "0x60000E9")]
	public static NativeSlice<T> Slice(NativeSlice<T> thisSlice, int start, int length) { }

}

