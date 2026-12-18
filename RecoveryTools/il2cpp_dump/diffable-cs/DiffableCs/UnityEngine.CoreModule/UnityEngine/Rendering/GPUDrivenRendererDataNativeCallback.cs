namespace UnityEngine.Rendering;

[Token(Token = "0x200035A")]
internal sealed class GPUDrivenRendererDataNativeCallback : MulticastDelegate
{

	[Address(RVA = "0x1A6B2B4", Offset = "0x1A6B2B4", Length = "0xA0")]
	[Token(Token = "0x600127C")]
	public GPUDrivenRendererDataNativeCallback(object object, IntPtr method) { }

	[Address(RVA = "0x1A6B354", Offset = "0x1A6B354", Length = "0x14")]
	[Token(Token = "0x600127D")]
	public override void Invoke(in GPUDrivenRendererGroupDataNative rendererDataNative, List<Mesh> meshes, List<Material> materials, GPUDrivenRendererDataCallback callback) { }

}

