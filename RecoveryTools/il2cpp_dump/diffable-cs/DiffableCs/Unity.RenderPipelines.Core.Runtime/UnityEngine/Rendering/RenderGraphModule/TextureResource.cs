namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("TextureResource ({desc.name})")]
[Token(Token = "0x2000275")]
internal class TextureResource : RenderGraphResource<TextureDesc, RTHandle>
{
	[Token(Token = "0x4000AFC")]
	private static int m_TextureCreationIndex; //Field offset: 0x0

	[Address(RVA = "0x1979CC4", Offset = "0x1979CC4", Length = "0x48")]
	[Token(Token = "0x6001161")]
	public TextureResource() { }

	[Address(RVA = "0x1979650", Offset = "0x1979650", Length = "0x3F0")]
	[Token(Token = "0x600115C")]
	public virtual void CreateGraphicsResource() { }

	[Address(RVA = "0x1979648", Offset = "0x1979648", Length = "0x8")]
	[Token(Token = "0x600115B")]
	public virtual int GetDescHashCode() { }

	[Address(RVA = "0x19795DC", Offset = "0x19795DC", Length = "0x6C")]
	[Token(Token = "0x600115A")]
	public virtual string GetName() { }

	[Address(RVA = "0x1979AD8", Offset = "0x1979AD8", Length = "0x110")]
	[Token(Token = "0x600115F")]
	public virtual void LogCreation(RenderGraphLogger logger) { }

	[Address(RVA = "0x1979BE8", Offset = "0x1979BE8", Length = "0xDC")]
	[Token(Token = "0x6001160")]
	public virtual void LogRelease(RenderGraphLogger logger) { }

	[Address(RVA = "0x1979A64", Offset = "0x1979A64", Length = "0x74")]
	[Token(Token = "0x600115E")]
	public virtual void ReleaseGraphicsResource() { }

	[Address(RVA = "0x1979A40", Offset = "0x1979A40", Length = "0x24")]
	[Token(Token = "0x600115D")]
	public virtual void UpdateGraphicsResource() { }

}

