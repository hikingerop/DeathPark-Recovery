namespace UnityEngine.Rendering.RenderGraphModule;

[MovedFrom(True, "UnityEngine.Experimental.Rendering.RenderGraphModule", "UnityEngine.Rendering.RenderGraphModule", null)]
[Token(Token = "0x2000243")]
public sealed class BaseRenderFunc : MulticastDelegate
{

	[Address(RVA = "0xF95A20", Offset = "0xF95A20", Length = "0x108")]
	[Token(Token = "0x6000FA0")]
	public BaseRenderFunc`2(object object, IntPtr method) { }

	[Address(RVA = "0xF95B3C", Offset = "0xF95B3C", Length = "0x84")]
	[Token(Token = "0x6000FA2")]
	public override IAsyncResult BeginInvoke(PassData data, ContextType renderGraphContext, AsyncCallback callback, object object) { }

	[Address(RVA = "0xF95BC0", Offset = "0xF95BC0", Length = "0xC")]
	[Token(Token = "0x6000FA3")]
	public override void EndInvoke(IAsyncResult result) { }

	[Address(RVA = "0xF95B28", Offset = "0xF95B28", Length = "0x14")]
	[Token(Token = "0x6000FA1")]
	public override void Invoke(PassData data, ContextType renderGraphContext) { }

}

