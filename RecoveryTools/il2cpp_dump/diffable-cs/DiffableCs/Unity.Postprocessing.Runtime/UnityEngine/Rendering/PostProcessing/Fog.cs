namespace UnityEngine.Rendering.PostProcessing;

[Preserve]
[Token(Token = "0x200002A")]
public sealed class Fog
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40000AF")]
	[Tooltip("Enables the internal deferred fog pass. Actual fog settings should be set in the Lighting panel.")]
	public bool enabled; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x40000B0")]
	[Tooltip("Mark true for the fog to ignore the skybox")]
	public bool excludeSkybox; //Field offset: 0x11

	[Address(RVA = "0x17B5220", Offset = "0x17B5220", Length = "0x10")]
	[Token(Token = "0x600004E")]
	public Fog() { }

	[Address(RVA = "0x17B4EA0", Offset = "0x17B4EA0", Length = "0x8")]
	[Token(Token = "0x600004B")]
	internal DepthTextureMode GetCameraFlags() { }

	[Address(RVA = "0x17B4EA8", Offset = "0x17B4EA8", Length = "0x108")]
	[Token(Token = "0x600004C")]
	internal bool IsEnabledAndSupported(PostProcessRenderContext context) { }

	[Address(RVA = "0x17B4FB0", Offset = "0x17B4FB0", Length = "0x270")]
	[Token(Token = "0x600004D")]
	internal void Render(PostProcessRenderContext context) { }

}

