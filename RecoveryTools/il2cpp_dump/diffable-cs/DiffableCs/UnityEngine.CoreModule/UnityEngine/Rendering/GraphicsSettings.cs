namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Camera/GraphicsSettings.h")]
[StaticAccessor("GetGraphicsSettings()", StaticAccessorType::Dot (0))]
[Token(Token = "0x20002F1")]
public sealed class GraphicsSettings : object
{
	[Token(Token = "0x400088B")]
	private static Lazy<RenderPipelineGlobalSettings> s_CurrentRenderPipelineGlobalSettings; //Field offset: 0x0

	[Token(Token = "0x17000281")]
	public static RenderPipelineAsset currentRenderPipeline
	{
		[Address(RVA = "0x1A4E580", Offset = "0x1A4E580", Length = "0x9C")]
		[Token(Token = "0x6000F08")]
		 get { } //Length: 156
	}

	[Token(Token = "0x17000283")]
	public static Type currentRenderPipelineAssetType
	{
		[Address(RVA = "0x1A4EB54", Offset = "0x1A4EB54", Length = "0x84")]
		[Token(Token = "0x6000F0A")]
		 get { } //Length: 132
	}

	[Token(Token = "0x17000285")]
	public static RenderPipelineAsset defaultRenderPipeline
	{
		[Address(RVA = "0x1A4ED60", Offset = "0x1A4ED60", Length = "0x9C")]
		[Token(Token = "0x6000F0D")]
		 get { } //Length: 156
		[Address(RVA = "0x1A4EDFC", Offset = "0x1A4EDFC", Length = "0x5C")]
		[Token(Token = "0x6000F0E")]
		 set { } //Length: 92
	}

	[NativeName("CurrentRenderPipeline")]
	[Token(Token = "0x17000280")]
	private static ScriptableObject INTERNAL_currentRenderPipeline
	{
		[Address(RVA = "0x1A4EA20", Offset = "0x1A4EA20", Length = "0x84")]
		[Token(Token = "0x6000F07")]
		private get { } //Length: 132
	}

	[NativeName("DefaultRenderPipeline")]
	[Token(Token = "0x17000284")]
	private static ScriptableObject INTERNAL_defaultRenderPipeline
	{
		[Address(RVA = "0x1A4EBD8", Offset = "0x1A4EBD8", Length = "0x84")]
		[Token(Token = "0x6000F0B")]
		private get { } //Length: 132
		[Address(RVA = "0x1A4EC84", Offset = "0x1A4EC84", Length = "0xA0")]
		[Token(Token = "0x6000F0C")]
		private set { } //Length: 160
	}

	[Token(Token = "0x17000282")]
	public static bool isScriptableRenderPipelineEnabled
	{
		[Address(RVA = "0x1A4EACC", Offset = "0x1A4EACC", Length = "0x88")]
		[Token(Token = "0x6000F09")]
		 get { } //Length: 136
	}

	[Token(Token = "0x1700027F")]
	public static bool lightsUseLinearIntensity
	{
		[Address(RVA = "0x1A4E9F8", Offset = "0x1A4E9F8", Length = "0x28")]
		[Token(Token = "0x6000F06")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x1A4F338", Offset = "0x1A4F338", Length = "0xDC")]
	[Token(Token = "0x6000F12")]
	private static GraphicsSettings() { }

	[Address(RVA = "0x1A4E580", Offset = "0x1A4E580", Length = "0x9C")]
	[Token(Token = "0x6000F08")]
	public static RenderPipelineAsset get_currentRenderPipeline() { }

	[Address(RVA = "0x1A4EB54", Offset = "0x1A4EB54", Length = "0x84")]
	[Token(Token = "0x6000F0A")]
	public static Type get_currentRenderPipelineAssetType() { }

	[Address(RVA = "0x1A4ED60", Offset = "0x1A4ED60", Length = "0x9C")]
	[Token(Token = "0x6000F0D")]
	public static RenderPipelineAsset get_defaultRenderPipeline() { }

	[Address(RVA = "0x1A4EA20", Offset = "0x1A4EA20", Length = "0x84")]
	[Token(Token = "0x6000F07")]
	private static ScriptableObject get_INTERNAL_currentRenderPipeline() { }

	[Address(RVA = "0x1A4EAA4", Offset = "0x1A4EAA4", Length = "0x28")]
	[Token(Token = "0x6000F14")]
	private static IntPtr get_INTERNAL_currentRenderPipeline_Injected() { }

	[Address(RVA = "0x1A4EBD8", Offset = "0x1A4EBD8", Length = "0x84")]
	[Token(Token = "0x6000F0B")]
	private static ScriptableObject get_INTERNAL_defaultRenderPipeline() { }

	[Address(RVA = "0x1A4EC5C", Offset = "0x1A4EC5C", Length = "0x28")]
	[Token(Token = "0x6000F15")]
	private static IntPtr get_INTERNAL_defaultRenderPipeline_Injected() { }

	[Address(RVA = "0x1A4EACC", Offset = "0x1A4EACC", Length = "0x88")]
	[Token(Token = "0x6000F09")]
	public static bool get_isScriptableRenderPipelineEnabled() { }

	[Address(RVA = "0x1A4E9F8", Offset = "0x1A4E9F8", Length = "0x28")]
	[Token(Token = "0x6000F06")]
	public static bool get_lightsUseLinearIntensity() { }

	[Address(RVA = "0x1A4F0F4", Offset = "0x1A4F0F4", Length = "0x244")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000F11")]
	[VisibleToOtherModules]
	internal static Material GetDefaultMaterial(DefaultMaterialType type) { }

	[Address(RVA = "0x1A4EE94", Offset = "0x1A4EE94", Length = "0x260")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000F10")]
	[VisibleToOtherModules]
	internal static Shader GetDefaultShader(DefaultShaderType type) { }

	[Address(RVA = "0xF270BC", Offset = "0xF270BC", Length = "0x6C")]
	[Token(Token = "0x6000F04")]
	public static T GetRenderPipelineSettings() { }

	[Address(RVA = "0xF27128", Offset = "0xF27128", Length = "0xF0")]
	[Token(Token = "0x6000F00")]
	public static RenderPipelineGlobalSettings GetSettingsForRenderPipeline() { }

	[Address(RVA = "0x1A4EE58", Offset = "0x1A4EE58", Length = "0x3C")]
	[NativeName("GetShaderModeScript")]
	[Token(Token = "0x6000F0F")]
	public static BuiltinShaderMode GetShaderMode(BuiltinShaderType type) { }

	[Address(RVA = "0x1A4E474", Offset = "0x1A4E474", Length = "0x10C")]
	[Token(Token = "0x6000F01")]
	private static RenderPipelineGlobalSettings Internal_GetCurrentRenderPipelineGlobalSettings() { }

	[Address(RVA = "0x1A4E23C", Offset = "0x1A4E23C", Length = "0x1FC")]
	[NativeName("GetSettingsForRenderPipeline")]
	[Token(Token = "0x6000EFF")]
	private static object Internal_GetSettingsForRenderPipeline(string renderpipelineName) { }

	[Address(RVA = "0x1A4E438", Offset = "0x1A4E438", Length = "0x3C")]
	[Token(Token = "0x6000F13")]
	private static IntPtr Internal_GetSettingsForRenderPipeline_Injected(ref ManagedSpanWrapper renderpipelineName) { }

	[Address(RVA = "0x1A4EDFC", Offset = "0x1A4EDFC", Length = "0x5C")]
	[Token(Token = "0x6000F0E")]
	public static void set_defaultRenderPipeline(RenderPipelineAsset value) { }

	[Address(RVA = "0x1A4EC84", Offset = "0x1A4EC84", Length = "0xA0")]
	[Token(Token = "0x6000F0C")]
	private static void set_INTERNAL_defaultRenderPipeline(ScriptableObject value) { }

	[Address(RVA = "0x1A4ED24", Offset = "0x1A4ED24", Length = "0x3C")]
	[Token(Token = "0x6000F16")]
	private static void set_INTERNAL_defaultRenderPipeline_Injected(IntPtr value) { }

	[Address(RVA = "0x1A4E92C", Offset = "0x1A4E92C", Length = "0xCC")]
	[Token(Token = "0x6000F03")]
	public static bool TryGetCurrentRenderPipelineGlobalSettings(out RenderPipelineGlobalSettings asset) { }

	[Address(RVA = "0xF27218", Offset = "0xF27218", Length = "0x140")]
	[Token(Token = "0x6000F05")]
	public static bool TryGetRenderPipelineSettings(out T settings) { }

	[Address(RVA = "0x1A4E61C", Offset = "0x1A4E61C", Length = "0x310")]
	[Token(Token = "0x6000F02")]
	internal static void ValidateSetRenderPipelineAsset(RenderPipelineAsset newRenderPipelineAsset) { }

}

