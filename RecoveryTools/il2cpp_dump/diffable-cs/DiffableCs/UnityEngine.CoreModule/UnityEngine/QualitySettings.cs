namespace UnityEngine;

[NativeHeader("Runtime/Misc/PlayerSettings.h")]
[NativeHeader("Runtime/Graphics/QualitySettings.h")]
[StaticAccessor("GetQualitySettings()", StaticAccessorType::Dot (0))]
[Token(Token = "0x20000CA")]
public sealed class QualitySettings : object
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000258")]
	private static Action<Int32, Int32> activeQualityLevelChanged; //Field offset: 0x0

	[Token(Token = "0x170000C7")]
	public static ColorSpace activeColorSpace
	{
		[Address(RVA = "0x1A04E68", Offset = "0x1A04E68", Length = "0x28")]
		[NativeName("GetColorSpace")]
		[StaticAccessor("GetPlayerSettings()", StaticAccessorType::Dot (0))]
		[Token(Token = "0x60003E3")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170000C3")]
	public static int globalTextureMipmapLimit
	{
		[Address(RVA = "0x1A04BE0", Offset = "0x1A04BE0", Length = "0x3C")]
		[Token(Token = "0x60003DD")]
		 set { } //Length: 60
	}

	[NativeName("RenderPipeline")]
	[Token(Token = "0x170000C5")]
	private static ScriptableObject INTERNAL_renderPipeline
	{
		[Address(RVA = "0x1A04C58", Offset = "0x1A04C58", Length = "0x60")]
		[Token(Token = "0x60003DF")]
		private get { } //Length: 96
		[Address(RVA = "0x1A04CE0", Offset = "0x1A04CE0", Length = "0x7C")]
		[Token(Token = "0x60003E0")]
		private set { } //Length: 124
	}

	[Token(Token = "0x170000C6")]
	public static RenderPipelineAsset renderPipeline
	{
		[Address(RVA = "0x1A04D98", Offset = "0x1A04D98", Length = "0x70")]
		[Token(Token = "0x60003E1")]
		 get { } //Length: 112
		[Address(RVA = "0x1A04E08", Offset = "0x1A04E08", Length = "0x60")]
		[Token(Token = "0x60003E2")]
		 set { } //Length: 96
	}

	[Token(Token = "0x170000C4")]
	public static int vSyncCount
	{
		[Address(RVA = "0x1A04C1C", Offset = "0x1A04C1C", Length = "0x3C")]
		[Token(Token = "0x60003DE")]
		 set { } //Length: 60
	}

	[Address(RVA = "0x1A04E68", Offset = "0x1A04E68", Length = "0x28")]
	[NativeName("GetColorSpace")]
	[StaticAccessor("GetPlayerSettings()", StaticAccessorType::Dot (0))]
	[Token(Token = "0x60003E3")]
	public static ColorSpace get_activeColorSpace() { }

	[Address(RVA = "0x1A04C58", Offset = "0x1A04C58", Length = "0x60")]
	[Token(Token = "0x60003DF")]
	private static ScriptableObject get_INTERNAL_renderPipeline() { }

	[Address(RVA = "0x1A04CB8", Offset = "0x1A04CB8", Length = "0x28")]
	[Token(Token = "0x60003E4")]
	private static IntPtr get_INTERNAL_renderPipeline_Injected() { }

	[Address(RVA = "0x1A04D98", Offset = "0x1A04D98", Length = "0x70")]
	[Token(Token = "0x60003E1")]
	public static RenderPipelineAsset get_renderPipeline() { }

	[Address(RVA = "0x1A04B68", Offset = "0x1A04B68", Length = "0x78")]
	[RequiredByNativeCode]
	[Token(Token = "0x60003DC")]
	internal static void OnActiveQualityLevelChanged(int previousQualityLevel, int currentQualityLevel) { }

	[Address(RVA = "0x1A04BE0", Offset = "0x1A04BE0", Length = "0x3C")]
	[Token(Token = "0x60003DD")]
	public static void set_globalTextureMipmapLimit(int value) { }

	[Address(RVA = "0x1A04CE0", Offset = "0x1A04CE0", Length = "0x7C")]
	[Token(Token = "0x60003E0")]
	private static void set_INTERNAL_renderPipeline(ScriptableObject value) { }

	[Address(RVA = "0x1A04D5C", Offset = "0x1A04D5C", Length = "0x3C")]
	[Token(Token = "0x60003E5")]
	private static void set_INTERNAL_renderPipeline_Injected(IntPtr value) { }

	[Address(RVA = "0x1A04E08", Offset = "0x1A04E08", Length = "0x60")]
	[Token(Token = "0x60003E2")]
	public static void set_renderPipeline(RenderPipelineAsset value) { }

	[Address(RVA = "0x1A04C1C", Offset = "0x1A04C1C", Length = "0x3C")]
	[Token(Token = "0x60003DE")]
	public static void set_vSyncCount(int value) { }

}

