namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x200025D")]
internal class BufferPool : RenderGraphResourcePool<GraphicsBuffer>
{

	[Address(RVA = "0x1972534", Offset = "0x1972534", Length = "0x6C")]
	[Token(Token = "0x6001092")]
	public BufferPool() { }

	[Address(RVA = "0x1972450", Offset = "0x1972450", Length = "0x40")]
	[Token(Token = "0x600108E")]
	protected virtual string GetResourceName(in GraphicsBuffer res) { }

	[Address(RVA = "0x1972490", Offset = "0x1972490", Length = "0x44")]
	[Token(Token = "0x600108F")]
	protected virtual long GetResourceSize(in GraphicsBuffer res) { }

	[Address(RVA = "0x19724D4", Offset = "0x19724D4", Length = "0x40")]
	[Token(Token = "0x6001090")]
	protected virtual string GetResourceTypeName() { }

	[Address(RVA = "0x1972514", Offset = "0x1972514", Length = "0x20")]
	[Token(Token = "0x6001091")]
	protected virtual int GetSortIndex(GraphicsBuffer res) { }

	[Address(RVA = "0x1972438", Offset = "0x1972438", Length = "0x18")]
	[Token(Token = "0x600108D")]
	protected virtual void ReleaseInternalResource(GraphicsBuffer res) { }

}

