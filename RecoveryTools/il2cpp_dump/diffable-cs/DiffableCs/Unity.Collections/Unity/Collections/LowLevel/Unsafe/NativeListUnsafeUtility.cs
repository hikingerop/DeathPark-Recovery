namespace Unity.Collections.LowLevel.Unsafe;

[Extension]
[GenerateTestsForBurstCompatibility]
[Token(Token = "0x200003E")]
public static class NativeListUnsafeUtility
{

	[Address(RVA = "0xF411F4", Offset = "0xF411F4", Length = "0x14")]
	[Extension]
	[GenerateTestsForBurstCompatibility(GenericTypeArguments = new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(int)})]
	[Token(Token = "0x6000077")]
	public static T* GetUnsafeReadOnlyPtr(NativeList<T> list) { }

}

