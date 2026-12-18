namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("RenderPass: {name} (Index:{index} Async:{enableAsyncCompute})")]
[Token(Token = "0x2000252")]
internal sealed class ComputeRenderGraphPass : BaseRenderGraphPass<PassData, ComputeGraphContext>
{
	[Token(Token = "0x4000A70")]
	internal static ComputeGraphContext c; //Field offset: 0x0

	[Address(RVA = "0xFAA66C", Offset = "0xFAA66C", Length = "0xBC")]
	[Token(Token = "0x600106C")]
	private static ComputeRenderGraphPass`1() { }

	[Address(RVA = "0xFAA664", Offset = "0xFAA664", Length = "0x8")]
	[Token(Token = "0x600106B")]
	public ComputeRenderGraphPass`1() { }

	[Address(RVA = "0xFAA534", Offset = "0xFAA534", Length = "0xC8")]
	[Token(Token = "0x6001069")]
	public virtual void Execute(InternalRenderGraphContext renderGraphContext) { }

	[Address(RVA = "0xFAA5FC", Offset = "0xFAA5FC", Length = "0x68")]
	[Token(Token = "0x600106A")]
	public virtual void Release(RenderGraphObjectPool pool) { }

}

