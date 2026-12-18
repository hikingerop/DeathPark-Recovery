namespace UnityEngine.Rendering;

[StaticAccessor("AsyncGPUReadbackManager::GetInstance()", StaticAccessorType::Dot (0))]
[Token(Token = "0x20002C7")]
public static class AsyncGPUReadback
{

	[Address(RVA = "0x1A4D23C", Offset = "0x1A4D23C", Length = "0x60")]
	[Token(Token = "0x6000ECC")]
	public static AsyncGPUReadbackRequest Request(GraphicsBuffer src, Action<AsyncGPUReadbackRequest> callback = null) { }

	[Address(RVA = "0x1A4D29C", Offset = "0x1A4D29C", Length = "0xA8")]
	[NativeMethod("Request")]
	[Token(Token = "0x6000ECD")]
	private static AsyncGPUReadbackRequest Request_Internal_GraphicsBuffer_1(GraphicsBuffer buffer, AsyncRequestNativeArrayData* data) { }

	[Address(RVA = "0x1A4D344", Offset = "0x1A4D344", Length = "0x54")]
	[Token(Token = "0x6000ECE")]
	private static void Request_Internal_GraphicsBuffer_1_Injected(IntPtr buffer, AsyncRequestNativeArrayData* data, out AsyncGPUReadbackRequest ret) { }

}

