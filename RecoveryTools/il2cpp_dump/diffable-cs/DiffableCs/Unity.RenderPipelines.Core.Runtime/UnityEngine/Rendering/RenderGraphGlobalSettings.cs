namespace UnityEngine.Rendering;

[CategoryInfo(Name = "Render Graph", Order = 50)]
[ElementInfo(Order = 0)]
[SupportedOnRenderPipeline(new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {})]
[Token(Token = "0x2000159")]
public class RenderGraphGlobalSettings : IRenderPipelineGraphicsSettings
{
	[Token(Token = "0x200015A")]
	private enum Version
	{
		Initial = 0,
		Count = 1,
		Last = 0,
	}

	[FieldOffset(Offset = "0x10")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40006BC")]
	private Version m_version; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[RecreatePipelineOnChange]
	[SerializeField]
	[Token(Token = "0x40006BD")]
	[Tooltip("Enable caching of render graph compilation from one frame to another.")]
	private bool m_EnableCompilationCaching; //Field offset: 0x14
	[FieldOffset(Offset = "0x15")]
	[RecreatePipelineOnChange]
	[SerializeField]
	[Token(Token = "0x40006BE")]
	[Tooltip("Enable validity checks of render graph in Editor and Development mode. Always disabled in Release build.")]
	private bool m_EnableValidityChecks; //Field offset: 0x15

	[Token(Token = "0x1700013E")]
	public bool enableCompilationCaching
	{
		[Address(RVA = "0x192F5A0", Offset = "0x192F5A0", Length = "0x8")]
		[Token(Token = "0x6000A93")]
		 get { } //Length: 8
		[Address(RVA = "0x192F5A8", Offset = "0x192F5A8", Length = "0x88")]
		[Token(Token = "0x6000A94")]
		 set { } //Length: 136
	}

	[Token(Token = "0x1700013F")]
	public bool enableValidityChecks
	{
		[Address(RVA = "0x192F630", Offset = "0x192F630", Length = "0x8")]
		[Token(Token = "0x6000A95")]
		 get { } //Length: 8
		[Address(RVA = "0x192F638", Offset = "0x192F638", Length = "0x88")]
		[Token(Token = "0x6000A96")]
		 set { } //Length: 136
	}

	[Token(Token = "0x1700013C")]
	private override bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		[Address(RVA = "0x192F590", Offset = "0x192F590", Length = "0x8")]
		[Token(Token = "0x6000A91")]
		private get { } //Length: 8
	}

	[Token(Token = "0x1700013D")]
	private override int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.version
	{
		[Address(RVA = "0x192F598", Offset = "0x192F598", Length = "0x8")]
		[Token(Token = "0x6000A92")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x192F6C0", Offset = "0x192F6C0", Length = "0x10")]
	[Token(Token = "0x6000A97")]
	public RenderGraphGlobalSettings() { }

	[Address(RVA = "0x192F5A0", Offset = "0x192F5A0", Length = "0x8")]
	[Token(Token = "0x6000A93")]
	public bool get_enableCompilationCaching() { }

	[Address(RVA = "0x192F630", Offset = "0x192F630", Length = "0x8")]
	[Token(Token = "0x6000A95")]
	public bool get_enableValidityChecks() { }

	[Address(RVA = "0x192F5A8", Offset = "0x192F5A8", Length = "0x88")]
	[Token(Token = "0x6000A94")]
	public void set_enableCompilationCaching(bool value) { }

	[Address(RVA = "0x192F638", Offset = "0x192F638", Length = "0x88")]
	[Token(Token = "0x6000A96")]
	public void set_enableValidityChecks(bool value) { }

	[Address(RVA = "0x192F590", Offset = "0x192F590", Length = "0x8")]
	[Token(Token = "0x6000A91")]
	private override bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

	[Address(RVA = "0x192F598", Offset = "0x192F598", Length = "0x8")]
	[Token(Token = "0x6000A92")]
	private override int UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_version() { }

}

