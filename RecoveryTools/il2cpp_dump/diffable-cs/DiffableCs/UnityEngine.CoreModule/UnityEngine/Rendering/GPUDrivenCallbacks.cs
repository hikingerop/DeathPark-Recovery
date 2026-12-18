namespace UnityEngine.Rendering;

[RequiredByNativeCode]
[Token(Token = "0x200035B")]
internal static class GPUDrivenCallbacks
{

	[Address(RVA = "0x1A6B368", Offset = "0x1A6B368", Length = "0x20")]
	[RequiredByNativeCode(GenerateProxy = True)]
	[Token(Token = "0x600127E")]
	public static void InvokeGPUDrivenLODGroupDataNativeCallback(GPUDrivenLODGroupDataNativeCallback callback, in GPUDrivenLODGroupDataNative lodGroupDataNative, GPUDrivenLODGroupDataCallback target) { }

	[Address(RVA = "0x1A6B388", Offset = "0x1A6B388", Length = "0x20")]
	[RequiredByNativeCode(GenerateProxy = True)]
	[Token(Token = "0x600127F")]
	public static void InvokeGPUDrivenRendererDataNativeCallback(GPUDrivenRendererDataNativeCallback callback, in GPUDrivenRendererGroupDataNative rendererDataNative, List<Mesh> meshes, List<Material> materials, GPUDrivenRendererDataCallback target) { }

}

