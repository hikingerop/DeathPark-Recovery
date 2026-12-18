namespace UnityEngine.Rendering;

[Token(Token = "0x2000359")]
internal sealed class GPUDrivenRendererDataCallback : MulticastDelegate
{

	[Address(RVA = "0x1A6B200", Offset = "0x1A6B200", Length = "0xA0")]
	[Token(Token = "0x600127A")]
	public GPUDrivenRendererDataCallback(object object, IntPtr method) { }

	[Address(RVA = "0x1A6B2A0", Offset = "0x1A6B2A0", Length = "0x14")]
	[Token(Token = "0x600127B")]
	public override void Invoke(in GPUDrivenRendererGroupData rendererData, IList<Mesh> meshes, IList<Material> materials) { }

}

