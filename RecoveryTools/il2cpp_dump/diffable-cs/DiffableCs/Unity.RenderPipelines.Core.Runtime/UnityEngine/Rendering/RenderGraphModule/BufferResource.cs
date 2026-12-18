namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("BufferResource ({desc.name})")]
[Token(Token = "0x200025C")]
internal class BufferResource : RenderGraphResource<BufferDesc, GraphicsBuffer>
{

	[Address(RVA = "0x19723F0", Offset = "0x19723F0", Length = "0x48")]
	[Token(Token = "0x600108C")]
	public BufferResource() { }

	[Address(RVA = "0x1972100", Offset = "0x1972100", Length = "0x90")]
	[Token(Token = "0x6001087")]
	public virtual void CreateGraphicsResource() { }

	[Address(RVA = "0x19720B8", Offset = "0x19720B8", Length = "0x48")]
	[Token(Token = "0x6001086")]
	public virtual int GetDescHashCode() { }

	[Address(RVA = "0x1972064", Offset = "0x1972064", Length = "0x54")]
	[Token(Token = "0x6001085")]
	public virtual string GetName() { }

	[Address(RVA = "0x1972238", Offset = "0x1972238", Length = "0xDC")]
	[Token(Token = "0x600108A")]
	public virtual void LogCreation(RenderGraphLogger logger) { }

	[Address(RVA = "0x1972314", Offset = "0x1972314", Length = "0xDC")]
	[Token(Token = "0x600108B")]
	public virtual void LogRelease(RenderGraphLogger logger) { }

	[Address(RVA = "0x19721C4", Offset = "0x19721C4", Length = "0x74")]
	[Token(Token = "0x6001089")]
	public virtual void ReleaseGraphicsResource() { }

	[Address(RVA = "0x1972190", Offset = "0x1972190", Length = "0x34")]
	[Token(Token = "0x6001088")]
	public virtual void UpdateGraphicsResource() { }

}

