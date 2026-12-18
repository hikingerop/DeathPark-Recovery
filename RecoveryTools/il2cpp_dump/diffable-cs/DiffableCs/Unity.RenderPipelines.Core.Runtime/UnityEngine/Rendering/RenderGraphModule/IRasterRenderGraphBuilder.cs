namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x2000224")]
public interface IRasterRenderGraphBuilder : IBaseRenderGraphBuilder, IDisposable
{

	[Address(RVA = "0x195D95C", Offset = "0x195D95C", Length = "0xD0")]
	[Token(Token = "0x6000EE5")]
	public void SetInputAttachment(TextureHandle tex, int index, AccessFlags flags = 1) { }

	[Token(Token = "0x6000EE6")]
	public void SetInputAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice) { }

	[Token(Token = "0x6000EE9")]
	public TextureHandle SetRandomAccessAttachment(TextureHandle tex, int index, AccessFlags flags = 3) { }

	[Address(RVA = "0x195D88C", Offset = "0x195D88C", Length = "0xD0")]
	[Token(Token = "0x6000EE3")]
	public void SetRenderAttachment(TextureHandle tex, int index, AccessFlags flags = 2) { }

	[Token(Token = "0x6000EE4")]
	public void SetRenderAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice) { }

	[Address(RVA = "0x195DA2C", Offset = "0x195DA2C", Length = "0xC8")]
	[Token(Token = "0x6000EE7")]
	public void SetRenderAttachmentDepth(TextureHandle tex, AccessFlags flags = 2) { }

	[Token(Token = "0x6000EE8")]
	public void SetRenderAttachmentDepth(TextureHandle tex, AccessFlags flags, int mipLevel, int depthSlice) { }

	[Token(Token = "0x6000EEC")]
	public void SetRenderFunc(BaseRenderFunc<PassData, RasterGraphContext> renderFunc) { }

	[Token(Token = "0x6000EEA")]
	public BufferHandle UseBufferRandomAccess(BufferHandle tex, int index, AccessFlags flags = 1) { }

	[Token(Token = "0x6000EEB")]
	public BufferHandle UseBufferRandomAccess(BufferHandle tex, int index, bool preserveCounterValue, AccessFlags flags = 1) { }

}

