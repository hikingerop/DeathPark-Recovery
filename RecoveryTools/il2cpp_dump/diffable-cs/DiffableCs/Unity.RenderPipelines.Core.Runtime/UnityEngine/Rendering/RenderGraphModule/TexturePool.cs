namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x2000276")]
internal class TexturePool : RenderGraphResourcePool<RTHandle>
{

	[Address(RVA = "0x19736D4", Offset = "0x19736D4", Length = "0x6C")]
	[Token(Token = "0x6001167")]
	public TexturePool() { }

	[Address(RVA = "0x1979D24", Offset = "0x1979D24", Length = "0x24")]
	[Token(Token = "0x6001163")]
	protected virtual string GetResourceName(in RTHandle res) { }

	[Address(RVA = "0x1979D48", Offset = "0x1979D48", Length = "0x1C")]
	[Token(Token = "0x6001164")]
	protected virtual long GetResourceSize(in RTHandle res) { }

	[Address(RVA = "0x1979D64", Offset = "0x1979D64", Length = "0x40")]
	[Token(Token = "0x6001165")]
	protected virtual string GetResourceTypeName() { }

	[Address(RVA = "0x1979DA4", Offset = "0x1979DA4", Length = "0x18")]
	[Token(Token = "0x6001166")]
	protected virtual int GetSortIndex(RTHandle res) { }

	[Address(RVA = "0x1979D0C", Offset = "0x1979D0C", Length = "0x18")]
	[Token(Token = "0x6001162")]
	protected virtual void ReleaseInternalResource(RTHandle res) { }

}

