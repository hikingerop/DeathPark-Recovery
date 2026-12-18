namespace UnityEngine.Rendering.RenderGraphModule;

[DebuggerDisplay("RenderPass: {name} (Index:{index} Async:{enableAsyncCompute})")]
[Token(Token = "0x2000250")]
internal abstract class BaseRenderGraphPass : RenderGraphPass
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A6D")]
	internal PassData data; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A6E")]
	internal BaseRenderFunc<PassData, TRenderGraphContext> renderFunc; //Field offset: 0x0

	[Address(RVA = "0xF95CC4", Offset = "0xF95CC4", Length = "0x8")]
	[Token(Token = "0x6001064")]
	protected BaseRenderGraphPass`2() { }

	[Address(RVA = "0xF95C70", Offset = "0xF95C70", Length = "0x54")]
	[Token(Token = "0x6001063")]
	public virtual int GetRenderFuncHash() { }

	[Address(RVA = "0xF95C60", Offset = "0xF95C60", Length = "0x10")]
	[Token(Token = "0x6001062")]
	public virtual bool HasRenderFunc() { }

	[Address(RVA = "0xF95BCC", Offset = "0xF95BCC", Length = "0x5C")]
	[Token(Token = "0x6001060")]
	public void Initialize(int passIndex, PassData passData, string passName, RenderGraphPassType passType, ProfilingSampler sampler) { }

	[Address(RVA = "0xF95C28", Offset = "0xF95C28", Length = "0x38")]
	[Token(Token = "0x6001061")]
	public virtual void Release(RenderGraphObjectPool pool) { }

}

