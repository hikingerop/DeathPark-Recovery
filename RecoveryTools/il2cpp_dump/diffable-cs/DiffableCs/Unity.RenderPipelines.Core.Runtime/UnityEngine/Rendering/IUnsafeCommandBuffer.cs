namespace UnityEngine.Rendering;

[Token(Token = "0x2000023")]
public interface IUnsafeCommandBuffer : IBaseCommandBuffer, IRasterCommandBuffer, IComputeCommandBuffer
{

	[Token(Token = "0x6000240")]
	public void Clear() { }

	[Token(Token = "0x6000241")]
	public void SetRenderTarget(RenderTargetIdentifier rt) { }

	[Token(Token = "0x6000242")]
	public void SetRenderTarget(RenderTargetIdentifier rt, RenderBufferLoadAction loadAction, RenderBufferStoreAction storeAction) { }

	[Token(Token = "0x6000243")]
	public void SetRenderTarget(RenderTargetIdentifier rt, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	[Token(Token = "0x6000244")]
	public void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel) { }

	[Token(Token = "0x6000245")]
	public void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel, CubemapFace cubemapFace) { }

	[Token(Token = "0x6000246")]
	public void SetRenderTarget(RenderTargetIdentifier rt, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Token(Token = "0x6000247")]
	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth) { }

	[Token(Token = "0x6000248")]
	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel) { }

	[Token(Token = "0x6000249")]
	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace) { }

	[Token(Token = "0x600024A")]
	public void SetRenderTarget(RenderTargetIdentifier color, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Token(Token = "0x600024B")]
	public void SetRenderTarget(RenderTargetIdentifier color, RenderBufferLoadAction colorLoadAction, RenderBufferStoreAction colorStoreAction, RenderTargetIdentifier depth, RenderBufferLoadAction depthLoadAction, RenderBufferStoreAction depthStoreAction) { }

	[Token(Token = "0x600024C")]
	public void SetRenderTarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth) { }

	[Token(Token = "0x600024D")]
	public void SetRenderTarget(RenderTargetIdentifier[] colors, RenderTargetIdentifier depth, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Token(Token = "0x600024E")]
	public void SetRenderTarget(RenderTargetBinding binding, int mipLevel, CubemapFace cubemapFace, int depthSlice) { }

	[Token(Token = "0x600024F")]
	public void SetRenderTarget(RenderTargetBinding binding) { }

}

