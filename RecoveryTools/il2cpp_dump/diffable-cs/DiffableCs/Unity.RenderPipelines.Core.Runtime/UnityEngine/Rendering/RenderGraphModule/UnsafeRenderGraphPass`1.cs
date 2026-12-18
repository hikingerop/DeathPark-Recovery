namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("RenderPass: {name} (Index:{index} Async:{enableAsyncCompute})")]
[Token(Token = "0x2000254")]
internal sealed class UnsafeRenderGraphPass : BaseRenderGraphPass<PassData, UnsafeGraphContext>
{
	[Token(Token = "0x4000A72")]
	internal static UnsafeGraphContext c; //Field offset: 0x0

	[Address(RVA = "0x1080224", Offset = "0x1080224", Length = "0xBC")]
	[Token(Token = "0x6001074")]
	private static UnsafeRenderGraphPass`1() { }

	[Address(RVA = "0x1080214", Offset = "0x1080214", Length = "0x10")]
	[Token(Token = "0x6001073")]
	public UnsafeRenderGraphPass`1() { }

	[Address(RVA = "0x10800E4", Offset = "0x10800E4", Length = "0xC8")]
	[Token(Token = "0x6001071")]
	public virtual void Execute(InternalRenderGraphContext renderGraphContext) { }

	[Address(RVA = "0x10801AC", Offset = "0x10801AC", Length = "0x68")]
	[Token(Token = "0x6001072")]
	public virtual void Release(RenderGraphObjectPool pool) { }

}

