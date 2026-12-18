namespace UnityEngine.Rendering;

[CategoryInfo(Name = "Additional Shader Stripping Settings", Order = 40)]
[ElementInfo(Order = 0)]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
[Token(Token = "0x2000166")]
public class ShaderStrippingSetting : IRenderPipelineGraphicsSettings
{
	[Token(Token = "0x2000167")]
	public enum Version
	{
		Initial = 0,
	}

	[FieldOffset(Offset = "0x10")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40006D2")]
	private Version m_Version; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[SerializeField]
	[Token(Token = "0x40006D3")]
	[Tooltip("Controls whether to output shader variant information to a file.")]
	private bool m_ExportShaderVariants; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x40006D4")]
	[Tooltip("Controls the level of logging of shader variant information outputted during the build process. Information appears in the Unity Console when the build finishes.")]
	private ShaderVariantLogLevel m_ShaderVariantLogLevel; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[SerializeField]
	[Token(Token = "0x40006D5")]
	[Tooltip("When enabled, all debug display shader variants are removed when you build for the Unity Player. This decreases build time, but prevents the use of most Rendering Debugger features in Player builds.")]
	private bool m_StripRuntimeDebugShaders; //Field offset: 0x1C

	[Token(Token = "0x1700014D")]
	public bool exportShaderVariants
	{
		[Address(RVA = "0x192F930", Offset = "0x192F930", Length = "0x8")]
		[Token(Token = "0x6000AB7")]
		 get { } //Length: 8
		[Address(RVA = "0x192F938", Offset = "0x192F938", Length = "0x88")]
		[Token(Token = "0x6000AB8")]
		 set { } //Length: 136
	}

	[Token(Token = "0x1700014E")]
	public ShaderVariantLogLevel shaderVariantLogLevel
	{
		[Address(RVA = "0x192F9C0", Offset = "0x192F9C0", Length = "0x8")]
		[Token(Token = "0x6000AB9")]
		 get { } //Length: 8
		[Address(RVA = "0x192F9C8", Offset = "0x192F9C8", Length = "0x84")]
		[Token(Token = "0x6000ABA")]
		 set { } //Length: 132
	}

	[Token(Token = "0x1700014F")]
	public bool stripRuntimeDebugShaders
	{
		[Address(RVA = "0x192FA4C", Offset = "0x192FA4C", Length = "0x8")]
		[Token(Token = "0x6000ABB")]
		 get { } //Length: 8
		[Address(RVA = "0x192FA54", Offset = "0x192FA54", Length = "0x88")]
		[Token(Token = "0x6000ABC")]
		 set { } //Length: 136
	}

	[Token(Token = "0x1700014C")]
	private override bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		[Address(RVA = "0x192F928", Offset = "0x192F928", Length = "0x8")]
		[Token(Token = "0x6000AB6")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700014B")]
	public override int version
	{
		[Address(RVA = "0x192F920", Offset = "0x192F920", Length = "0x8")]
		[Token(Token = "0x6000AB5")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x192FADC", Offset = "0x192FADC", Length = "0x14")]
	[Token(Token = "0x6000ABD")]
	public ShaderStrippingSetting() { }

	[Address(RVA = "0x192F930", Offset = "0x192F930", Length = "0x8")]
	[Token(Token = "0x6000AB7")]
	public bool get_exportShaderVariants() { }

	[Address(RVA = "0x192F9C0", Offset = "0x192F9C0", Length = "0x8")]
	[Token(Token = "0x6000AB9")]
	public ShaderVariantLogLevel get_shaderVariantLogLevel() { }

	[Address(RVA = "0x192FA4C", Offset = "0x192FA4C", Length = "0x8")]
	[Token(Token = "0x6000ABB")]
	public bool get_stripRuntimeDebugShaders() { }

	[Address(RVA = "0x192F920", Offset = "0x192F920", Length = "0x8")]
	[Token(Token = "0x6000AB5")]
	public override int get_version() { }

	[Address(RVA = "0x192F938", Offset = "0x192F938", Length = "0x88")]
	[Token(Token = "0x6000AB8")]
	public void set_exportShaderVariants(bool value) { }

	[Address(RVA = "0x192F9C8", Offset = "0x192F9C8", Length = "0x84")]
	[Token(Token = "0x6000ABA")]
	public void set_shaderVariantLogLevel(ShaderVariantLogLevel value) { }

	[Address(RVA = "0x192FA54", Offset = "0x192FA54", Length = "0x88")]
	[Token(Token = "0x6000ABC")]
	public void set_stripRuntimeDebugShaders(bool value) { }

	[Address(RVA = "0x192F928", Offset = "0x192F928", Length = "0x8")]
	[Token(Token = "0x6000AB6")]
	private override bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

