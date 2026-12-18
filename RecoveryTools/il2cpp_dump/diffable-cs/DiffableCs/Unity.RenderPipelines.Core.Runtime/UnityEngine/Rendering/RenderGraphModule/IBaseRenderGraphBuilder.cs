namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x2000221")]
public interface IBaseRenderGraphBuilder : IDisposable
{

	[Token(Token = "0x6000EDF")]
	public void AllowGlobalStateModification(bool value) { }

	[Token(Token = "0x6000EDE")]
	public void AllowPassCulling(bool value) { }

	[Token(Token = "0x6000EDA")]
	public BufferHandle CreateTransientBuffer(in BufferDesc desc) { }

	[Token(Token = "0x6000EDB")]
	public BufferHandle CreateTransientBuffer(in BufferHandle computebuffer) { }

	[Token(Token = "0x6000ED8")]
	public TextureHandle CreateTransientTexture(in TextureDesc desc) { }

	[Token(Token = "0x6000ED9")]
	public TextureHandle CreateTransientTexture(in TextureHandle texture) { }

	[Token(Token = "0x6000EDD")]
	public void EnableAsyncCompute(bool value) { }

	[Token(Token = "0x6000EE0")]
	public void EnableFoveatedRasterization(bool value) { }

	[Token(Token = "0x6000ED6")]
	public void SetGlobalTextureAfterPass(in TextureHandle input, int propertyId) { }

	[Token(Token = "0x6000ED5")]
	public void UseAllGlobalTextures(bool enable) { }

	[Token(Token = "0x6000ED7")]
	public BufferHandle UseBuffer(in BufferHandle input, AccessFlags flags = 1) { }

	[Token(Token = "0x6000ED4")]
	public void UseGlobalTexture(int propertyId, AccessFlags flags = 1) { }

	[Token(Token = "0x6000EDC")]
	public void UseRendererList(in RendererListHandle input) { }

	[Token(Token = "0x6000ED3")]
	public void UseTexture(in TextureHandle input, AccessFlags flags = 1) { }

}

