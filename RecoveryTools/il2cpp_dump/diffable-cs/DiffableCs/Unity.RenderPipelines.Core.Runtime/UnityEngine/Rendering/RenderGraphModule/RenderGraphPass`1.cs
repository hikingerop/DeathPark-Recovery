namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("RenderPass: {name} (Index:{index} Async:{enableAsyncCompute})")]
[Token(Token = "0x2000251")]
internal sealed class RenderGraphPass : BaseRenderGraphPass<PassData, RenderGraphContext>
{
	[Token(Token = "0x4000A6F")]
	internal static RenderGraphContext c; //Field offset: 0x0

	[Address(RVA = "0x10458B0", Offset = "0x10458B0", Length = "0x4")]
	[Token(Token = "0x6001068")]
	private static RenderGraphPass`1() { }

	[Address(RVA = "0x10458A0", Offset = "0x10458A0", Length = "0x10")]
	[Token(Token = "0x6001067")]
	public RenderGraphPass`1() { }

	[Address(RVA = "0x104576C", Offset = "0x104576C", Length = "0xCC")]
	[Token(Token = "0x6001065")]
	public virtual void Execute(InternalRenderGraphContext renderGraphContext) { }

	[Address(RVA = "0x1045838", Offset = "0x1045838", Length = "0x68")]
	[Token(Token = "0x6001066")]
	public virtual void Release(RenderGraphObjectPool pool) { }

}

