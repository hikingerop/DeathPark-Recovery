namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Graphics/AsyncGPUReadbackManaged.h")]
[Token(Token = "0x20002C6")]
[UsedByNativeCode]
internal struct AsyncRequestNativeArrayData
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400075F")]
	public Void* nativeArrayBuffer; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000760")]
	public long lengthInBytes; //Field offset: 0x8

	[Address(RVA = "0xF012C0", Offset = "0xF012C0", Length = "0xCC")]
	[Token(Token = "0x6000ECB")]
	public static AsyncRequestNativeArrayData CreateAndCheckAccess(NativeArray<T> array) { }

}

