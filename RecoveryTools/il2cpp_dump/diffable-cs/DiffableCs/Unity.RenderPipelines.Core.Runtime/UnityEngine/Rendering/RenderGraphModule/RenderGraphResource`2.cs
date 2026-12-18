namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("Resource ({GetType().Name}:{GetName()})")]
[Token(Token = "0x200026F")]
internal abstract class RenderGraphResource : IRenderGraphResource
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000ACD")]
	public DescType desc; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000ACE")]
	public bool validDesc; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000ACF")]
	public ResType graphicsResource; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000AD0")]
	protected RenderGraphResourcePool<ResType> m_Pool; //Field offset: 0x0

	[Address(RVA = "0x1047590", Offset = "0x1047590", Length = "0x8")]
	[Token(Token = "0x600113B")]
	protected RenderGraphResource`2() { }

	[Address(RVA = "0x10476F8", Offset = "0x10476F8", Length = "0x178")]
	[Token(Token = "0x600113F")]
	public virtual void CreatePooledGraphicsResource(bool forceResourceCreation) { }

	[Address(RVA = "0x10476A0", Offset = "0x10476A0", Length = "0x30")]
	[Token(Token = "0x600113D")]
	public virtual bool IsCreated() { }

	[Address(RVA = "0x10476D0", Offset = "0x10476D0", Length = "0x28")]
	[Token(Token = "0x600113E")]
	public virtual void ReleaseGraphicsResource() { }

	[Address(RVA = "0x1047870", Offset = "0x1047870", Length = "0x168")]
	[Token(Token = "0x6001140")]
	public virtual void ReleasePooledGraphicsResource(int frameIndex) { }

	[Address(RVA = "0x1047598", Offset = "0x1047598", Length = "0x108")]
	[Token(Token = "0x600113C")]
	public virtual void Reset(IRenderGraphResourcePool pool = null) { }

}

