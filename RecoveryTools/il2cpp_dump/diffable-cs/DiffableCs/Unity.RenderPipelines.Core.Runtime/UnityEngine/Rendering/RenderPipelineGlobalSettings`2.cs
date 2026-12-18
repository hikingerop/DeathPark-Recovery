namespace UnityEngine.Rendering;

[Token(Token = "0x200015D")]
public abstract class RenderPipelineGlobalSettings : RenderPipelineGlobalSettings
{
	[CompilerGenerated]
	[Token(Token = "0x200015E")]
	private sealed class <>c
	{
		[Token(Token = "0x40006C4")]
		public static readonly <>c<TGlobalRenderPipelineSettings, TRenderPipeline> <>9; //Field offset: 0x0

		[Address(RVA = "0xF68BB8", Offset = "0xF68BB8", Length = "0xD8")]
		[Token(Token = "0x6000A9E")]
		private static <>c() { }

		[Address(RVA = "0xF68C90", Offset = "0xF68C90", Length = "0x8")]
		[Token(Token = "0x6000A9F")]
		public <>c() { }

		[Address(RVA = "0xF68C98", Offset = "0xF68C98", Length = "0x8C")]
		[Token(Token = "0x6000AA0")]
		internal TGlobalRenderPipelineSettings <.cctor>b__5_0() { }

	}

	[Token(Token = "0x40006C3")]
	private static Lazy<TGlobalRenderPipelineSettings> s_Instance; //Field offset: 0x0

	[Token(Token = "0x17000140")]
	public static TGlobalRenderPipelineSettings instance
	{
		[Address(RVA = "0x10479D8", Offset = "0x10479D8", Length = "0xB8")]
		[Token(Token = "0x6000A9A")]
		 get { } //Length: 184
	}

	[Address(RVA = "0x1047A9C", Offset = "0x1047A9C", Length = "0x1F4")]
	[Token(Token = "0x6000A9D")]
	private static RenderPipelineGlobalSettings`2() { }

	[Address(RVA = "0x1047A94", Offset = "0x1047A94", Length = "0x8")]
	[Token(Token = "0x6000A9C")]
	protected RenderPipelineGlobalSettings`2() { }

	[Address(RVA = "0x10479D8", Offset = "0x10479D8", Length = "0xB8")]
	[Token(Token = "0x6000A9A")]
	public static TGlobalRenderPipelineSettings get_instance() { }

	[Address(RVA = "0x1047A90", Offset = "0x1047A90", Length = "0x4")]
	[Token(Token = "0x6000A9B")]
	public override void Reset() { }

}

