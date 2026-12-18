namespace UnityEngine.Rendering.RenderGraphModule.Util;

[Category("Resources/Render Graph Helper Function Resources")]
[HideInInspector]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
[Token(Token = "0x200027F")]
internal class RenderGraphUtilsResources : IRenderPipelineResources, IRenderPipelineGraphicsSettings
{
	[Token(Token = "0x2000280")]
	internal enum Version
	{
		Initial = 0,
		Count = 1,
		Latest = 0,
	}

	[FieldOffset(Offset = "0x10")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000B42")]
	private Version m_Version; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[ResourcePath("Shaders/CoreCopy.shader", SearchType::ProjectPath (0))]
	[SerializeField]
	[Token(Token = "0x4000B43")]
	internal Shader m_CoreCopyPS; //Field offset: 0x18

	[Token(Token = "0x1700022A")]
	public Shader coreCopyPS
	{
		[Address(RVA = "0x197CC20", Offset = "0x197CC20", Length = "0x8")]
		[Token(Token = "0x6001186")]
		 get { } //Length: 8
		[Address(RVA = "0x197CC28", Offset = "0x197CC28", Length = "0x74")]
		[Token(Token = "0x6001187")]
		 set { } //Length: 116
	}

	[Token(Token = "0x17000229")]
	private override int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.version
	{
		[Address(RVA = "0x197CC18", Offset = "0x197CC18", Length = "0x8")]
		[Token(Token = "0x6001185")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x197CC9C", Offset = "0x197CC9C", Length = "0x8")]
	[Token(Token = "0x6001188")]
	public RenderGraphUtilsResources() { }

	[Address(RVA = "0x197CC20", Offset = "0x197CC20", Length = "0x8")]
	[Token(Token = "0x6001186")]
	public Shader get_coreCopyPS() { }

	[Address(RVA = "0x197CC28", Offset = "0x197CC28", Length = "0x74")]
	[Token(Token = "0x6001187")]
	public void set_coreCopyPS(Shader value) { }

	[Address(RVA = "0x197CC18", Offset = "0x197CC18", Length = "0x8")]
	[Token(Token = "0x6001185")]
	private override int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_version() { }

}

