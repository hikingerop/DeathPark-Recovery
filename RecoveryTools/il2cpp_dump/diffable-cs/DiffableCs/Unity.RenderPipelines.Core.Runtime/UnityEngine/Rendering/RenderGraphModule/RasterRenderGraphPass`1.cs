namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("RenderPass: {name} (Index:{index} Async:{enableAsyncCompute})")]
[Token(Token = "0x2000253")]
internal sealed class RasterRenderGraphPass : BaseRenderGraphPass<PassData, RasterGraphContext>
{
	[Token(Token = "0x4000A71")]
	internal static RasterGraphContext c; //Field offset: 0x0

	[Address(RVA = "0x103D7C8", Offset = "0x103D7C8", Length = "0x4")]
	[Token(Token = "0x6001070")]
	private static RasterRenderGraphPass`1() { }

	[Address(RVA = "0x103D7B8", Offset = "0x103D7B8", Length = "0x10")]
	[Token(Token = "0x600106F")]
	public RasterRenderGraphPass`1() { }

	[Address(RVA = "0x103D648", Offset = "0x103D648", Length = "0x108")]
	[Token(Token = "0x600106D")]
	public virtual void Execute(InternalRenderGraphContext renderGraphContext) { }

	[Address(RVA = "0x103D750", Offset = "0x103D750", Length = "0x68")]
	[Token(Token = "0x600106E")]
	public virtual void Release(RenderGraphObjectPool pool) { }

}

