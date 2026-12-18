namespace UnityEngine;

[NativeHeader("Runtime/Shaders/GraphicsCapsScriptBindings.h")]
[NativeHeader("Runtime/Misc/SystemInfoMemory.h")]
[NativeHeader("Runtime/Misc/SystemInfo.h")]
[NativeHeader("Runtime/Input/GetInput.h")]
[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
[NativeHeader("Runtime/Graphics/GraphicsFormatUtility.bindings.h")]
[NativeHeader("Runtime/Camera/RenderLoops/MotionVectorRenderLoop.h")]
[Token(Token = "0x20001AD")]
public sealed class SystemInfo
{

	[Token(Token = "0x170001E3")]
	public static CopyTextureSupport copyTextureSupport
	{
		[Address(RVA = "0x1A3BAA4", Offset = "0x1A3BAA4", Length = "0x28")]
		[Token(Token = "0x6000B8F")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001D7")]
	public static string deviceModel
	{
		[Address(RVA = "0x1A3B588", Offset = "0x1A3B588", Length = "0x4")]
		[Token(Token = "0x6000B83")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170001D8")]
	public static DeviceType deviceType
	{
		[Address(RVA = "0x1A3B64C", Offset = "0x1A3B64C", Length = "0x28")]
		[Token(Token = "0x6000B84")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001D6")]
	public static string deviceUniqueIdentifier
	{
		[Address(RVA = "0x1A3B4C4", Offset = "0x1A3B4C4", Length = "0x4")]
		[Token(Token = "0x6000B82")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170001E0")]
	public static FoveatedRenderingCaps foveatedRenderingCaps
	{
		[Address(RVA = "0x1A3B9B4", Offset = "0x1A3B9B4", Length = "0x28")]
		[Token(Token = "0x6000B8C")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001DA")]
	public static string graphicsDeviceName
	{
		[Address(RVA = "0x1A3B6EC", Offset = "0x1A3B6EC", Length = "0x4")]
		[Token(Token = "0x6000B86")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170001DC")]
	public static GraphicsDeviceType graphicsDeviceType
	{
		[Address(RVA = "0x1A3B800", Offset = "0x1A3B800", Length = "0x28")]
		[Token(Token = "0x6000B88")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001DB")]
	public static int graphicsDeviceVendorID
	{
		[Address(RVA = "0x1A3B7B0", Offset = "0x1A3B7B0", Length = "0x28")]
		[Token(Token = "0x6000B87")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001DE")]
	public static string graphicsDeviceVersion
	{
		[Address(RVA = "0x1A3B8A0", Offset = "0x1A3B8A0", Length = "0x4")]
		[Token(Token = "0x6000B8A")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170001D9")]
	public static int graphicsMemorySize
	{
		[Address(RVA = "0x1A3B69C", Offset = "0x1A3B69C", Length = "0x28")]
		[Token(Token = "0x6000B85")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001DF")]
	public static int graphicsShaderLevel
	{
		[Address(RVA = "0x1A3B964", Offset = "0x1A3B964", Length = "0x28")]
		[Token(Token = "0x6000B8B")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001DD")]
	public static bool graphicsUVStartsAtTop
	{
		[Address(RVA = "0x1A3B850", Offset = "0x1A3B850", Length = "0x28")]
		[Token(Token = "0x6000B89")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001EE")]
	public static long maxGraphicsBufferSize
	{
		[Address(RVA = "0x1A3A26C", Offset = "0x1A3A26C", Length = "0x28")]
		[Token(Token = "0x6000B9D")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001EC")]
	internal static int maxRenderTextureSize
	{
		[Address(RVA = "0x1A3BFE8", Offset = "0x1A3BFE8", Length = "0x28")]
		[Token(Token = "0x6000B9B")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		internal get { } //Length: 40
	}

	[Token(Token = "0x170001EB")]
	public static int maxTextureSize
	{
		[Address(RVA = "0x1A3BF98", Offset = "0x1A3BF98", Length = "0x28")]
		[Token(Token = "0x6000B9A")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001EA")]
	public static int maxTiledPixelStorageSize
	{
		[Address(RVA = "0x1A3BCD4", Offset = "0x1A3BCD4", Length = "0x28")]
		[Token(Token = "0x6000B96")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001D1")]
	public static string operatingSystem
	{
		[Address(RVA = "0x1A3B24C", Offset = "0x1A3B24C", Length = "0x4")]
		[Token(Token = "0x6000B7D")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170001D2")]
	public static OperatingSystemFamily operatingSystemFamily
	{
		[Address(RVA = "0x1A3B310", Offset = "0x1A3B310", Length = "0x28")]
		[Token(Token = "0x6000B7E")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001D4")]
	public static int processorCount
	{
		[Address(RVA = "0x1A3B424", Offset = "0x1A3B424", Length = "0x28")]
		[Token(Token = "0x6000B80")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001D3")]
	public static string processorType
	{
		[Address(RVA = "0x1A3B360", Offset = "0x1A3B360", Length = "0x4")]
		[Token(Token = "0x6000B7F")]
		 get { } //Length: 4
	}

	[Token(Token = "0x170001E7")]
	public static int supportedRenderTargetCount
	{
		[Address(RVA = "0x1A3BBE4", Offset = "0x1A3BBE4", Length = "0x28")]
		[Token(Token = "0x6000B93")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001E2")]
	public static bool supports3DRenderTextures
	{
		[Address(RVA = "0x1A3BA54", Offset = "0x1A3BA54", Length = "0x28")]
		[Token(Token = "0x6000B8E")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001E4")]
	public static bool supportsComputeShaders
	{
		[Address(RVA = "0x1A3BAF4", Offset = "0x1A3BAF4", Length = "0x28")]
		[Token(Token = "0x6000B90")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001ED")]
	public static bool supportsGraphicsFence
	{
		[Address(RVA = "0x1A3C038", Offset = "0x1A3C038", Length = "0x28")]
		[Token(Token = "0x6000B9C")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001F1")]
	public static bool supportsIndirectArgumentsBuffer
	{
		[Address(RVA = "0x1A3C150", Offset = "0x1A3C150", Length = "0x28")]
		[Token(Token = "0x6000BA0")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001E6")]
	public static bool supportsInstancing
	{
		[Address(RVA = "0x1A3BB94", Offset = "0x1A3BB94", Length = "0x28")]
		[Token(Token = "0x6000B92")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001E1")]
	public static bool supportsMotionVectors
	{
		[Address(RVA = "0x1A3BA04", Offset = "0x1A3BA04", Length = "0x28")]
		[Token(Token = "0x6000B8D")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001E8")]
	public static bool supportsMultisampleAutoResolve
	{
		[Address(RVA = "0x1A3BC34", Offset = "0x1A3BC34", Length = "0x28")]
		[Token(Token = "0x6000B94")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001F0")]
	public static bool supportsMultiview
	{
		[Address(RVA = "0x1A3C100", Offset = "0x1A3C100", Length = "0x28")]
		[Token(Token = "0x6000B9F")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001E5")]
	public static bool supportsRenderTargetArrayIndexFromVertexShader
	{
		[Address(RVA = "0x1A3BB44", Offset = "0x1A3BB44", Length = "0x28")]
		[Token(Token = "0x6000B91")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001D5")]
	public static int systemMemorySize
	{
		[Address(RVA = "0x1A3B474", Offset = "0x1A3B474", Length = "0x28")]
		[Token(Token = "0x6000B81")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001EF")]
	public static bool usesLoadStoreActions
	{
		[Address(RVA = "0x1A3C0B0", Offset = "0x1A3C0B0", Length = "0x28")]
		[Token(Token = "0x6000B9E")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170001E9")]
	public static bool usesReversedZBuffer
	{
		[Address(RVA = "0x1A3BC84", Offset = "0x1A3BC84", Length = "0x28")]
		[Token(Token = "0x6000B95")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x1A3BAA4", Offset = "0x1A3BAA4", Length = "0x28")]
	[Token(Token = "0x6000B8F")]
	public static CopyTextureSupport get_copyTextureSupport() { }

	[Address(RVA = "0x1A3B588", Offset = "0x1A3B588", Length = "0x4")]
	[Token(Token = "0x6000B83")]
	public static string get_deviceModel() { }

	[Address(RVA = "0x1A3B64C", Offset = "0x1A3B64C", Length = "0x28")]
	[Token(Token = "0x6000B84")]
	public static DeviceType get_deviceType() { }

	[Address(RVA = "0x1A3B4C4", Offset = "0x1A3B4C4", Length = "0x4")]
	[Token(Token = "0x6000B82")]
	public static string get_deviceUniqueIdentifier() { }

	[Address(RVA = "0x1A3B9B4", Offset = "0x1A3B9B4", Length = "0x28")]
	[Token(Token = "0x6000B8C")]
	public static FoveatedRenderingCaps get_foveatedRenderingCaps() { }

	[Address(RVA = "0x1A3B6EC", Offset = "0x1A3B6EC", Length = "0x4")]
	[Token(Token = "0x6000B86")]
	public static string get_graphicsDeviceName() { }

	[Address(RVA = "0x1A3B800", Offset = "0x1A3B800", Length = "0x28")]
	[Token(Token = "0x6000B88")]
	public static GraphicsDeviceType get_graphicsDeviceType() { }

	[Address(RVA = "0x1A3B7B0", Offset = "0x1A3B7B0", Length = "0x28")]
	[Token(Token = "0x6000B87")]
	public static int get_graphicsDeviceVendorID() { }

	[Address(RVA = "0x1A3B8A0", Offset = "0x1A3B8A0", Length = "0x4")]
	[Token(Token = "0x6000B8A")]
	public static string get_graphicsDeviceVersion() { }

	[Address(RVA = "0x1A3B69C", Offset = "0x1A3B69C", Length = "0x28")]
	[Token(Token = "0x6000B85")]
	public static int get_graphicsMemorySize() { }

	[Address(RVA = "0x1A3B964", Offset = "0x1A3B964", Length = "0x28")]
	[Token(Token = "0x6000B8B")]
	public static int get_graphicsShaderLevel() { }

	[Address(RVA = "0x1A3B850", Offset = "0x1A3B850", Length = "0x28")]
	[Token(Token = "0x6000B89")]
	public static bool get_graphicsUVStartsAtTop() { }

	[Address(RVA = "0x1A3A26C", Offset = "0x1A3A26C", Length = "0x28")]
	[Token(Token = "0x6000B9D")]
	public static long get_maxGraphicsBufferSize() { }

	[Address(RVA = "0x1A3BFE8", Offset = "0x1A3BFE8", Length = "0x28")]
	[Token(Token = "0x6000B9B")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static int get_maxRenderTextureSize() { }

	[Address(RVA = "0x1A3BF98", Offset = "0x1A3BF98", Length = "0x28")]
	[Token(Token = "0x6000B9A")]
	public static int get_maxTextureSize() { }

	[Address(RVA = "0x1A3BCD4", Offset = "0x1A3BCD4", Length = "0x28")]
	[Token(Token = "0x6000B96")]
	public static int get_maxTiledPixelStorageSize() { }

	[Address(RVA = "0x1A3B24C", Offset = "0x1A3B24C", Length = "0x4")]
	[Token(Token = "0x6000B7D")]
	public static string get_operatingSystem() { }

	[Address(RVA = "0x1A3B310", Offset = "0x1A3B310", Length = "0x28")]
	[Token(Token = "0x6000B7E")]
	public static OperatingSystemFamily get_operatingSystemFamily() { }

	[Address(RVA = "0x1A3B424", Offset = "0x1A3B424", Length = "0x28")]
	[Token(Token = "0x6000B80")]
	public static int get_processorCount() { }

	[Address(RVA = "0x1A3B360", Offset = "0x1A3B360", Length = "0x4")]
	[Token(Token = "0x6000B7F")]
	public static string get_processorType() { }

	[Address(RVA = "0x1A3BBE4", Offset = "0x1A3BBE4", Length = "0x28")]
	[Token(Token = "0x6000B93")]
	public static int get_supportedRenderTargetCount() { }

	[Address(RVA = "0x1A3BA54", Offset = "0x1A3BA54", Length = "0x28")]
	[Token(Token = "0x6000B8E")]
	public static bool get_supports3DRenderTextures() { }

	[Address(RVA = "0x1A3BAF4", Offset = "0x1A3BAF4", Length = "0x28")]
	[Token(Token = "0x6000B90")]
	public static bool get_supportsComputeShaders() { }

	[Address(RVA = "0x1A3C038", Offset = "0x1A3C038", Length = "0x28")]
	[Token(Token = "0x6000B9C")]
	public static bool get_supportsGraphicsFence() { }

	[Address(RVA = "0x1A3C150", Offset = "0x1A3C150", Length = "0x28")]
	[Token(Token = "0x6000BA0")]
	public static bool get_supportsIndirectArgumentsBuffer() { }

	[Address(RVA = "0x1A3BB94", Offset = "0x1A3BB94", Length = "0x28")]
	[Token(Token = "0x6000B92")]
	public static bool get_supportsInstancing() { }

	[Address(RVA = "0x1A3BA04", Offset = "0x1A3BA04", Length = "0x28")]
	[Token(Token = "0x6000B8D")]
	public static bool get_supportsMotionVectors() { }

	[Address(RVA = "0x1A3BC34", Offset = "0x1A3BC34", Length = "0x28")]
	[Token(Token = "0x6000B94")]
	public static bool get_supportsMultisampleAutoResolve() { }

	[Address(RVA = "0x1A3C100", Offset = "0x1A3C100", Length = "0x28")]
	[Token(Token = "0x6000B9F")]
	public static bool get_supportsMultiview() { }

	[Address(RVA = "0x1A3BB44", Offset = "0x1A3BB44", Length = "0x28")]
	[Token(Token = "0x6000B91")]
	public static bool get_supportsRenderTargetArrayIndexFromVertexShader() { }

	[Address(RVA = "0x1A3B474", Offset = "0x1A3B474", Length = "0x28")]
	[Token(Token = "0x6000B81")]
	public static int get_systemMemorySize() { }

	[Address(RVA = "0x1A3C0B0", Offset = "0x1A3C0B0", Length = "0x28")]
	[Token(Token = "0x6000B9E")]
	public static bool get_usesLoadStoreActions() { }

	[Address(RVA = "0x1A3BC84", Offset = "0x1A3BC84", Length = "0x28")]
	[Token(Token = "0x6000B95")]
	public static bool get_usesReversedZBuffer() { }

	[Address(RVA = "0x1A3C34C", Offset = "0x1A3C34C", Length = "0x44")]
	[FreeFunction("ScriptingGraphicsCaps::GetCompatibleFormat")]
	[Token(Token = "0x6000BC1")]
	public static GraphicsFormat GetCompatibleFormat(GraphicsFormat format, GraphicsFormatUsage usage) { }

	[Address(RVA = "0x1A3BACC", Offset = "0x1A3BACC", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::GetCopyTextureSupport")]
	[Token(Token = "0x6000BB3")]
	private static CopyTextureSupport GetCopyTextureSupport() { }

	[Address(RVA = "0x1A3B58C", Offset = "0x1A3B58C", Length = "0xC0")]
	[FreeFunction("systeminfo::GetDeviceModel")]
	[Token(Token = "0x6000BA7")]
	private static string GetDeviceModel() { }

	[Address(RVA = "0x1A3C254", Offset = "0x1A3C254", Length = "0x3C")]
	[Token(Token = "0x6000BCB")]
	private static void GetDeviceModel_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A3B674", Offset = "0x1A3B674", Length = "0x28")]
	[FreeFunction("systeminfo::GetDeviceType")]
	[Token(Token = "0x6000BA8")]
	private static DeviceType GetDeviceType() { }

	[Address(RVA = "0x1A3B4C8", Offset = "0x1A3B4C8", Length = "0xC0")]
	[FreeFunction("systeminfo::GetDeviceUniqueIdentifier")]
	[Token(Token = "0x6000BA6")]
	private static string GetDeviceUniqueIdentifier() { }

	[Address(RVA = "0x1A3C218", Offset = "0x1A3C218", Length = "0x3C")]
	[Token(Token = "0x6000BCA")]
	private static void GetDeviceUniqueIdentifier_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A3B9DC", Offset = "0x1A3B9DC", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::GetFoveatedRenderingCaps")]
	[Token(Token = "0x6000BB0")]
	private static FoveatedRenderingCaps GetFoveatedRenderingCaps() { }

	[Address(RVA = "0x1A3B6F0", Offset = "0x1A3B6F0", Length = "0xC0")]
	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceName")]
	[Token(Token = "0x6000BAA")]
	private static string GetGraphicsDeviceName() { }

	[Address(RVA = "0x1A3C290", Offset = "0x1A3C290", Length = "0x3C")]
	[Token(Token = "0x6000BCC")]
	private static void GetGraphicsDeviceName_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A3B828", Offset = "0x1A3B828", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceType")]
	[Token(Token = "0x6000BAC")]
	private static GraphicsDeviceType GetGraphicsDeviceType() { }

	[Address(RVA = "0x1A3B7D8", Offset = "0x1A3B7D8", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVendorID")]
	[Token(Token = "0x6000BAB")]
	private static int GetGraphicsDeviceVendorID() { }

	[Address(RVA = "0x1A3B8A4", Offset = "0x1A3B8A4", Length = "0xC0")]
	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVersion")]
	[Token(Token = "0x6000BAE")]
	private static string GetGraphicsDeviceVersion() { }

	[Address(RVA = "0x1A3C2CC", Offset = "0x1A3C2CC", Length = "0x3C")]
	[Token(Token = "0x6000BCD")]
	private static void GetGraphicsDeviceVersion_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A3C390", Offset = "0x1A3C390", Length = "0x3C")]
	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsFormat")]
	[Token(Token = "0x6000BC2")]
	public static GraphicsFormat GetGraphicsFormat(DefaultFormat format) { }

	[Address(RVA = "0x1A3B6C4", Offset = "0x1A3B6C4", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsMemorySize")]
	[Token(Token = "0x6000BA9")]
	private static int GetGraphicsMemorySize() { }

	[Address(RVA = "0x1A3B98C", Offset = "0x1A3B98C", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsShaderLevel")]
	[Token(Token = "0x6000BAF")]
	private static int GetGraphicsShaderLevel() { }

	[Address(RVA = "0x1A3B878", Offset = "0x1A3B878", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsUVStartsAtTop")]
	[Token(Token = "0x6000BAD")]
	private static bool GetGraphicsUVStartsAtTop() { }

	[Address(RVA = "0x1A3C010", Offset = "0x1A3C010", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::GetMaxRenderTextureSize")]
	[Token(Token = "0x6000BBD")]
	private static int GetMaxRenderTextureSize() { }

	[Address(RVA = "0x1A3BFC0", Offset = "0x1A3BFC0", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::GetMaxTextureSize")]
	[Token(Token = "0x6000BBC")]
	private static int GetMaxTextureSize() { }

	[Address(RVA = "0x1A3B250", Offset = "0x1A3B250", Length = "0xC0")]
	[FreeFunction("systeminfo::GetOperatingSystem")]
	[Token(Token = "0x6000BA1")]
	private static string GetOperatingSystem() { }

	[Address(RVA = "0x1A3C1A0", Offset = "0x1A3C1A0", Length = "0x3C")]
	[Token(Token = "0x6000BC8")]
	private static void GetOperatingSystem_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A3B338", Offset = "0x1A3B338", Length = "0x28")]
	[FreeFunction("systeminfo::GetOperatingSystemFamily")]
	[Token(Token = "0x6000BA2")]
	private static OperatingSystemFamily GetOperatingSystemFamily() { }

	[Address(RVA = "0x1A3B49C", Offset = "0x1A3B49C", Length = "0x28")]
	[FreeFunction("systeminfo::GetPhysicalMemoryMB")]
	[Token(Token = "0x6000BA5")]
	private static int GetPhysicalMemoryMB() { }

	[Address(RVA = "0x1A3B44C", Offset = "0x1A3B44C", Length = "0x28")]
	[FreeFunction("systeminfo::GetProcessorCount")]
	[Token(Token = "0x6000BA4")]
	private static int GetProcessorCount() { }

	[Address(RVA = "0x1A3B364", Offset = "0x1A3B364", Length = "0xC0")]
	[FreeFunction("systeminfo::GetProcessorType")]
	[Token(Token = "0x6000BA3")]
	private static string GetProcessorType() { }

	[Address(RVA = "0x1A3C1DC", Offset = "0x1A3C1DC", Length = "0x3C")]
	[Token(Token = "0x6000BC9")]
	private static void GetProcessorType_Injected(out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A3C3CC", Offset = "0x1A3C3CC", Length = "0x44")]
	[FreeFunction("ScriptingGraphicsCaps::GetTiledRenderTargetStorageSize")]
	[Token(Token = "0x6000BC3")]
	public static int GetTiledRenderTargetStorageSize(GraphicsFormat format, int sampleCount) { }

	[Address(RVA = "0x1A3BE4C", Offset = "0x1A3BE4C", Length = "0x3C")]
	[FreeFunction("ScriptingGraphicsCaps::HasRenderTexture")]
	[Token(Token = "0x6000BBA")]
	private static bool HasRenderTextureNative(RenderTextureFormat format) { }

	[Address(RVA = "0x1A3C308", Offset = "0x1A3C308", Length = "0x44")]
	[FreeFunction("ScriptingGraphicsCaps::IsFormatSupported")]
	[Token(Token = "0x6000BC0")]
	public static bool IsFormatSupported(GraphicsFormat format, GraphicsFormatUsage usage) { }

	[Address(RVA = "0x1A3BD24", Offset = "0x1A3BD24", Length = "0x54")]
	[Token(Token = "0x6000B97")]
	private static bool IsValidEnumValue(Enum value) { }

	[Address(RVA = "0x1A3C088", Offset = "0x1A3C088", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::MaxGraphicsBufferSize")]
	[Token(Token = "0x6000BBF")]
	private static long MaxGraphicsBufferSize() { }

	[Address(RVA = "0x1A3BCFC", Offset = "0x1A3BCFC", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::MaxTiledPixelStorageSize")]
	[Token(Token = "0x6000BC7")]
	private static int MaxTiledPixelStorageSize() { }

	[Address(RVA = "0x1A3BC0C", Offset = "0x1A3BC0C", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::SupportedRenderTargetCount")]
	[Token(Token = "0x6000BB7")]
	private static int SupportedRenderTargetCount() { }

	[Address(RVA = "0x1A3BA7C", Offset = "0x1A3BA7C", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::Supports3DRenderTextures")]
	[Token(Token = "0x6000BB2")]
	private static bool Supports3DRenderTextures() { }

	[Address(RVA = "0x1A3BB1C", Offset = "0x1A3BB1C", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::SupportsComputeShaders")]
	[Token(Token = "0x6000BB4")]
	private static bool SupportsComputeShaders() { }

	[Address(RVA = "0x1A3C060", Offset = "0x1A3C060", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::SupportsGPUFence")]
	[Token(Token = "0x6000BBE")]
	private static bool SupportsGPUFence() { }

	[Address(RVA = "0x1A3C178", Offset = "0x1A3C178", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::SupportsIndirectArgumentsBuffer")]
	[Token(Token = "0x6000BC6")]
	private static bool SupportsIndirectArgumentsBuffer() { }

	[Address(RVA = "0x1A3BBBC", Offset = "0x1A3BBBC", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::SupportsInstancing")]
	[Token(Token = "0x6000BB6")]
	private static bool SupportsInstancing() { }

	[Address(RVA = "0x1A3BA2C", Offset = "0x1A3BA2C", Length = "0x28")]
	[FreeFunction("SupportsMotionVectors")]
	[Token(Token = "0x6000BB1")]
	private static bool SupportsMotionVectors() { }

	[Address(RVA = "0x1A3BC5C", Offset = "0x1A3BC5C", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::SupportsMultisampleAutoResolve")]
	[Token(Token = "0x6000BB8")]
	private static bool SupportsMultisampleAutoResolve() { }

	[Address(RVA = "0x1A3C128", Offset = "0x1A3C128", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::SupportsMultiview")]
	[Token(Token = "0x6000BC5")]
	private static bool SupportsMultiview() { }

	[Address(RVA = "0x1A3BB6C", Offset = "0x1A3BB6C", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::SupportsRenderTargetArrayIndexFromVertexShader")]
	[Token(Token = "0x6000BB5")]
	private static bool SupportsRenderTargetArrayIndexFromVertexShader() { }

	[Address(RVA = "0x1A3BD78", Offset = "0x1A3BD78", Length = "0xD4")]
	[Token(Token = "0x6000B98")]
	public static bool SupportsRenderTextureFormat(RenderTextureFormat format) { }

	[Address(RVA = "0x1A3BE88", Offset = "0x1A3BE88", Length = "0xD4")]
	[Token(Token = "0x6000B99")]
	public static bool SupportsTextureFormat(TextureFormat format) { }

	[Address(RVA = "0x1A3BF5C", Offset = "0x1A3BF5C", Length = "0x3C")]
	[FreeFunction("ScriptingGraphicsCaps::SupportsTextureFormat")]
	[Token(Token = "0x6000BBB")]
	private static bool SupportsTextureFormatNative(TextureFormat format) { }

	[Address(RVA = "0x1A3C0D8", Offset = "0x1A3C0D8", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::UsesLoadStoreActions")]
	[Token(Token = "0x6000BC4")]
	private static bool UsesLoadStoreActions() { }

	[Address(RVA = "0x1A3BCAC", Offset = "0x1A3BCAC", Length = "0x28")]
	[FreeFunction("ScriptingGraphicsCaps::UsesReversedZBuffer")]
	[Token(Token = "0x6000BB9")]
	private static bool UsesReversedZBuffer() { }

}

