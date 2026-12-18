namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x200026B")]
internal struct RendererListLegacyResource
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000AB4")]
	public RendererList rendererList; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000AB5")]
	public bool isActive; //Field offset: 0x18

	[Address(RVA = "0x1978490", Offset = "0x1978490", Length = "0x1C")]
	[Token(Token = "0x600111B")]
	internal RendererListLegacyResource(in bool active = false) { }

}

