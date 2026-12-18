namespace UnityEngine.Rendering;

[Token(Token = "0x2000307")]
public struct AttachmentDescriptor : IEquatable<AttachmentDescriptor>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008D0")]
	private RenderBufferLoadAction m_LoadAction; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40008D1")]
	private RenderBufferStoreAction m_StoreAction; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40008D2")]
	private GraphicsFormat m_Format; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008D3")]
	private RenderTargetIdentifier m_LoadStoreTarget; //Field offset: 0x10
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40008D4")]
	private RenderTargetIdentifier m_ResolveTarget; //Field offset: 0x38
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40008D5")]
	private Color m_ClearColor; //Field offset: 0x60
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40008D6")]
	private float m_ClearDepth; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x40008D7")]
	private uint m_ClearStencil; //Field offset: 0x74

	[Token(Token = "0x17000294")]
	public Color clearColor
	{
		[Address(RVA = "0x1A61484", Offset = "0x1A61484", Length = "0xC")]
		[Token(Token = "0x6001155")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000295")]
	public float clearDepth
	{
		[Address(RVA = "0x1A61490", Offset = "0x1A61490", Length = "0x8")]
		[Token(Token = "0x6001156")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000296")]
	public uint clearStencil
	{
		[Address(RVA = "0x1A61498", Offset = "0x1A61498", Length = "0x8")]
		[Token(Token = "0x6001157")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000290")]
	public RenderBufferLoadAction loadAction
	{
		[Address(RVA = "0x1A61448", Offset = "0x1A61448", Length = "0x8")]
		[Token(Token = "0x6001151")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000292")]
	public RenderTargetIdentifier loadStoreTarget
	{
		[Address(RVA = "0x1A61458", Offset = "0x1A61458", Length = "0x14")]
		[Token(Token = "0x6001153")]
		 set { } //Length: 20
	}

	[Token(Token = "0x17000293")]
	public RenderTargetIdentifier resolveTarget
	{
		[Address(RVA = "0x1A6146C", Offset = "0x1A6146C", Length = "0x18")]
		[Token(Token = "0x6001154")]
		 set { } //Length: 24
	}

	[Token(Token = "0x17000291")]
	public RenderBufferStoreAction storeAction
	{
		[Address(RVA = "0x1A61450", Offset = "0x1A61450", Length = "0x8")]
		[Token(Token = "0x6001152")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A614A0", Offset = "0x1A614A0", Length = "0xA4")]
	[Token(Token = "0x6001158")]
	public AttachmentDescriptor(GraphicsFormat format) { }

	[Address(RVA = "0x1A61544", Offset = "0x1A61544", Length = "0x114")]
	[Token(Token = "0x6001159")]
	public override bool Equals(AttachmentDescriptor other) { }

	[Address(RVA = "0x1A61658", Offset = "0x1A61658", Length = "0x90")]
	[Token(Token = "0x600115A")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A616E8", Offset = "0x1A616E8", Length = "0xF4")]
	[Token(Token = "0x600115B")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1A61484", Offset = "0x1A61484", Length = "0xC")]
	[Token(Token = "0x6001155")]
	public void set_clearColor(Color value) { }

	[Address(RVA = "0x1A61490", Offset = "0x1A61490", Length = "0x8")]
	[Token(Token = "0x6001156")]
	public void set_clearDepth(float value) { }

	[Address(RVA = "0x1A61498", Offset = "0x1A61498", Length = "0x8")]
	[Token(Token = "0x6001157")]
	public void set_clearStencil(uint value) { }

	[Address(RVA = "0x1A61448", Offset = "0x1A61448", Length = "0x8")]
	[Token(Token = "0x6001151")]
	public void set_loadAction(RenderBufferLoadAction value) { }

	[Address(RVA = "0x1A61458", Offset = "0x1A61458", Length = "0x14")]
	[Token(Token = "0x6001153")]
	public void set_loadStoreTarget(RenderTargetIdentifier value) { }

	[Address(RVA = "0x1A6146C", Offset = "0x1A6146C", Length = "0x18")]
	[Token(Token = "0x6001154")]
	public void set_resolveTarget(RenderTargetIdentifier value) { }

	[Address(RVA = "0x1A61450", Offset = "0x1A61450", Length = "0x8")]
	[Token(Token = "0x6001152")]
	public void set_storeAction(RenderBufferStoreAction value) { }

}

