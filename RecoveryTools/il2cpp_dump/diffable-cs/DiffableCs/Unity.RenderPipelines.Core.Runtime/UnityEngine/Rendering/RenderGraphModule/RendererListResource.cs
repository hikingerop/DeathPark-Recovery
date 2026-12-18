namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x200026A")]
internal struct RendererListResource
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000AB2")]
	public RendererListParams desc; //Field offset: 0x0
	[FieldOffset(Offset = "0x130")]
	[Token(Token = "0x4000AB3")]
	public RendererList rendererList; //Field offset: 0x130

	[Address(RVA = "0x1975E4C", Offset = "0x1975E4C", Length = "0x20")]
	[Token(Token = "0x600111A")]
	internal RendererListResource(in RendererListParams desc) { }

}

