namespace UnityEngine.Rendering;

[Token(Token = "0x20002DF")]
public struct RenderTargetBinding
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400082C")]
	private RenderTargetIdentifier[] m_ColorRenderTargets; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400082D")]
	private RenderTargetIdentifier m_DepthRenderTarget; //Field offset: 0x8
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400082E")]
	private RenderBufferLoadAction[] m_ColorLoadActions; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400082F")]
	private RenderBufferStoreAction[] m_ColorStoreActions; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000830")]
	private RenderBufferLoadAction m_DepthLoadAction; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000831")]
	private RenderBufferStoreAction m_DepthStoreAction; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000832")]
	private RenderTargetFlags m_Flags; //Field offset: 0x48

	[Token(Token = "0x1700027A")]
	public RenderBufferLoadAction[] colorLoadActions
	{
		[Address(RVA = "0x1A4E020", Offset = "0x1A4E020", Length = "0x8")]
		[Token(Token = "0x6000EF5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000278")]
	public RenderTargetIdentifier[] colorRenderTargets
	{
		[Address(RVA = "0x1A4E000", Offset = "0x1A4E000", Length = "0x8")]
		[Token(Token = "0x6000EF3")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700027B")]
	public RenderBufferStoreAction[] colorStoreActions
	{
		[Address(RVA = "0x1A4E028", Offset = "0x1A4E028", Length = "0x8")]
		[Token(Token = "0x6000EF6")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700027C")]
	public RenderBufferLoadAction depthLoadAction
	{
		[Address(RVA = "0x1A4E030", Offset = "0x1A4E030", Length = "0x8")]
		[Token(Token = "0x6000EF7")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000279")]
	public RenderTargetIdentifier depthRenderTarget
	{
		[Address(RVA = "0x1A4E008", Offset = "0x1A4E008", Length = "0x18")]
		[Token(Token = "0x6000EF4")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700027D")]
	public RenderBufferStoreAction depthStoreAction
	{
		[Address(RVA = "0x1A4E038", Offset = "0x1A4E038", Length = "0x8")]
		[Token(Token = "0x6000EF8")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700027E")]
	public RenderTargetFlags flags
	{
		[Address(RVA = "0x1A4E040", Offset = "0x1A4E040", Length = "0x8")]
		[Token(Token = "0x6000EF9")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A4E020", Offset = "0x1A4E020", Length = "0x8")]
	[Token(Token = "0x6000EF5")]
	public RenderBufferLoadAction[] get_colorLoadActions() { }

	[Address(RVA = "0x1A4E000", Offset = "0x1A4E000", Length = "0x8")]
	[Token(Token = "0x6000EF3")]
	public RenderTargetIdentifier[] get_colorRenderTargets() { }

	[Address(RVA = "0x1A4E028", Offset = "0x1A4E028", Length = "0x8")]
	[Token(Token = "0x6000EF6")]
	public RenderBufferStoreAction[] get_colorStoreActions() { }

	[Address(RVA = "0x1A4E030", Offset = "0x1A4E030", Length = "0x8")]
	[Token(Token = "0x6000EF7")]
	public RenderBufferLoadAction get_depthLoadAction() { }

	[Address(RVA = "0x1A4E008", Offset = "0x1A4E008", Length = "0x18")]
	[Token(Token = "0x6000EF4")]
	public RenderTargetIdentifier get_depthRenderTarget() { }

	[Address(RVA = "0x1A4E038", Offset = "0x1A4E038", Length = "0x8")]
	[Token(Token = "0x6000EF8")]
	public RenderBufferStoreAction get_depthStoreAction() { }

	[Address(RVA = "0x1A4E040", Offset = "0x1A4E040", Length = "0x8")]
	[Token(Token = "0x6000EF9")]
	public RenderTargetFlags get_flags() { }

}

