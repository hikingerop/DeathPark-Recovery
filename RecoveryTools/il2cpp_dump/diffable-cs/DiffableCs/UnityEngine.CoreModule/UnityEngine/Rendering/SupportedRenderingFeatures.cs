namespace UnityEngine.Rendering;

[Token(Token = "0x2000339")]
public class SupportedRenderingFeatures
{
	[Flags]
	[Token(Token = "0x200033B")]
	internal enum LightmapMixedBakeModes
	{
		None = 0,
		IndirectOnly = 1,
		Subtractive = 2,
		Shadowmask = 4,
	}

	[Flags]
	[Token(Token = "0x200033A")]
	internal enum ReflectionProbeModes
	{
		None = 0,
		Rotation = 1,
	}

	[Token(Token = "0x40009F9")]
	private static SupportedRenderingFeatures s_Active; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40009FA")]
	private ReflectionProbeModes <reflectionProbeModes>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40009FB")]
	private LightmapMixedBakeModes <defaultMixedLightingModes>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40009FC")]
	private LightmapMixedBakeModes <mixedLightingModes>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x40009FD")]
	private LightmapBakeType <lightmapBakeTypes>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40009FE")]
	private LightmapsMode <lightmapsModes>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40009FF")]
	private bool <enlightenLightmapper>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x25")]
	[Token(Token = "0x4000A00")]
	private bool <enlighten>k__BackingField; //Field offset: 0x25
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x26")]
	[Token(Token = "0x4000A01")]
	private bool <skyOcclusion>k__BackingField; //Field offset: 0x26
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x27")]
	[Token(Token = "0x4000A02")]
	private bool <lightProbeProxyVolumes>k__BackingField; //Field offset: 0x27
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A03")]
	private bool <motionVectors>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x29")]
	[Token(Token = "0x4000A04")]
	private bool <receiveShadows>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x2A")]
	[Token(Token = "0x4000A05")]
	private bool <reflectionProbes>k__BackingField; //Field offset: 0x2A
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x2B")]
	[Token(Token = "0x4000A06")]
	private bool <reflectionProbesBlendDistance>k__BackingField; //Field offset: 0x2B
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000A07")]
	private bool <rendererPriority>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x2D")]
	[Token(Token = "0x4000A08")]
	private bool <rendersUIOverlay>k__BackingField; //Field offset: 0x2D
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x2E")]
	[Token(Token = "0x4000A09")]
	private bool <overridesEnvironmentLighting>k__BackingField; //Field offset: 0x2E
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x2F")]
	[Token(Token = "0x4000A0A")]
	private bool <overridesFog>k__BackingField; //Field offset: 0x2F
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A0B")]
	private bool <overridesRealtimeReflectionProbes>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x31")]
	[Token(Token = "0x4000A0C")]
	private bool <overridesOtherLightingSettings>k__BackingField; //Field offset: 0x31
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x32")]
	[Token(Token = "0x4000A0D")]
	private bool <editableMaterialRenderQueue>k__BackingField; //Field offset: 0x32
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x33")]
	[Token(Token = "0x4000A0E")]
	private bool <overridesLODBias>k__BackingField; //Field offset: 0x33
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x4000A0F")]
	private bool <overridesMaximumLODLevel>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x35")]
	[Token(Token = "0x4000A10")]
	private bool <overridesEnableLODCrossFade>k__BackingField; //Field offset: 0x35
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x36")]
	[Token(Token = "0x4000A11")]
	private bool <rendererProbes>k__BackingField; //Field offset: 0x36
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x37")]
	[Token(Token = "0x4000A12")]
	private bool <particleSystemInstancing>k__BackingField; //Field offset: 0x37
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000A13")]
	private bool <ambientProbeBaking>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x39")]
	[Token(Token = "0x4000A14")]
	private bool <defaultReflectionProbeBaking>k__BackingField; //Field offset: 0x39
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x3A")]
	[Token(Token = "0x4000A15")]
	private bool <overridesShadowmask>k__BackingField; //Field offset: 0x3A
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x3B")]
	[Token(Token = "0x4000A16")]
	private bool <overridesLightProbeSystem>k__BackingField; //Field offset: 0x3B
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000A17")]
	private bool <supportsHDR>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x3D")]
	[Token(Token = "0x4000A18")]
	private bool <supportsClouds>k__BackingField; //Field offset: 0x3D
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000A19")]
	private string <overridesLightProbeSystemWarningMessage>k__BackingField; //Field offset: 0x40

	[Token(Token = "0x170002D7")]
	public static SupportedRenderingFeatures active
	{
		[Address(RVA = "0x1A697B8", Offset = "0x1A697B8", Length = "0xA0")]
		[Token(Token = "0x6001241")]
		 get { } //Length: 160
		[Address(RVA = "0x1A658B4", Offset = "0x1A658B4", Length = "0x5C")]
		[Token(Token = "0x6001242")]
		 set { } //Length: 92
	}

	[Token(Token = "0x170002DE")]
	public bool ambientProbeBaking
	{
		[Address(RVA = "0x1A69920", Offset = "0x1A69920", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001249")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002D8")]
	public LightmapMixedBakeModes defaultMixedLightingModes
	{
		[Address(RVA = "0x1A698F0", Offset = "0x1A698F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001243")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002DF")]
	public bool defaultReflectionProbeBaking
	{
		[Address(RVA = "0x1A69928", Offset = "0x1A69928", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600124A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002DC")]
	public bool enlighten
	{
		[Address(RVA = "0x1A69910", Offset = "0x1A69910", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001247")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002DA")]
	public LightmapBakeType lightmapBakeTypes
	{
		[Address(RVA = "0x1A69900", Offset = "0x1A69900", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001245")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002DB")]
	public LightmapsMode lightmapsModes
	{
		[Address(RVA = "0x1A69908", Offset = "0x1A69908", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001246")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002D9")]
	public LightmapMixedBakeModes mixedLightingModes
	{
		[Address(RVA = "0x1A698F8", Offset = "0x1A698F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001244")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002E0")]
	public bool overridesLightProbeSystem
	{
		[Address(RVA = "0x1A69930", Offset = "0x1A69930", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600124B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170002DD")]
	public bool rendersUIOverlay
	{
		[Address(RVA = "0x1A69918", Offset = "0x1A69918", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001248")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A69FEC", Offset = "0x1A69FEC", Length = "0x58")]
	[Token(Token = "0x6001259")]
	private static SupportedRenderingFeatures() { }

	[Address(RVA = "0x1A69858", Offset = "0x1A69858", Length = "0x98")]
	[Token(Token = "0x6001258")]
	public SupportedRenderingFeatures() { }

	[Address(RVA = "0x1A69FD0", Offset = "0x1A69FD0", Length = "0x1C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001257")]
	internal static void FallbackLightmapperByRef(IntPtr lightmapperPtr) { }

	[Address(RVA = "0x1A69938", Offset = "0x1A69938", Length = "0x134")]
	[RequiredByNativeCode]
	[Token(Token = "0x600124C")]
	internal static void FallbackMixedLightingModeByRef(IntPtr fallbackModePtr) { }

	[Address(RVA = "0x1A697B8", Offset = "0x1A697B8", Length = "0xA0")]
	[Token(Token = "0x6001241")]
	public static SupportedRenderingFeatures get_active() { }

	[Address(RVA = "0x1A69920", Offset = "0x1A69920", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001249")]
	public bool get_ambientProbeBaking() { }

	[Address(RVA = "0x1A698F0", Offset = "0x1A698F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001243")]
	public LightmapMixedBakeModes get_defaultMixedLightingModes() { }

	[Address(RVA = "0x1A69928", Offset = "0x1A69928", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600124A")]
	public bool get_defaultReflectionProbeBaking() { }

	[Address(RVA = "0x1A69910", Offset = "0x1A69910", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001247")]
	public bool get_enlighten() { }

	[Address(RVA = "0x1A69900", Offset = "0x1A69900", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001245")]
	public LightmapBakeType get_lightmapBakeTypes() { }

	[Address(RVA = "0x1A69908", Offset = "0x1A69908", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001246")]
	public LightmapsMode get_lightmapsModes() { }

	[Address(RVA = "0x1A698F8", Offset = "0x1A698F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001244")]
	public LightmapMixedBakeModes get_mixedLightingModes() { }

	[Address(RVA = "0x1A69930", Offset = "0x1A69930", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600124B")]
	public bool get_overridesLightProbeSystem() { }

	[Address(RVA = "0x1A69918", Offset = "0x1A69918", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001248")]
	public bool get_rendersUIOverlay() { }

	[Address(RVA = "0x1A69E68", Offset = "0x1A69E68", Length = "0x78")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001254")]
	internal static void IsAmbientProbeBakingSupported(IntPtr isSupportedPtr) { }

	[Address(RVA = "0x1A69EE0", Offset = "0x1A69EE0", Length = "0x78")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001255")]
	internal static void IsDefaultReflectionProbeBakingSupported(IntPtr isSupportedPtr) { }

	[Address(RVA = "0x1A69BE0", Offset = "0x1A69BE0", Length = "0x6C")]
	[Token(Token = "0x600124F")]
	internal static bool IsLightmapBakeTypeSupported(LightmapBakeType bakeType) { }

	[Address(RVA = "0x1A69C4C", Offset = "0x1A69C4C", Length = "0xF0")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001250")]
	internal static void IsLightmapBakeTypeSupportedByRef(LightmapBakeType bakeType, IntPtr isSupportedPtr) { }

	[Address(RVA = "0x1A69DC8", Offset = "0x1A69DC8", Length = "0x28")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001252")]
	internal static void IsLightmapperSupportedByRef(int lightmapper, IntPtr isSupportedPtr) { }

	[Address(RVA = "0x1A69D3C", Offset = "0x1A69D3C", Length = "0x8C")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001251")]
	internal static void IsLightmapsModeSupportedByRef(LightmapsMode mode, IntPtr isSupportedPtr) { }

	[Address(RVA = "0x1A69A6C", Offset = "0x1A69A6C", Length = "0x6C")]
	[Token(Token = "0x600124D")]
	internal static bool IsMixedLightingModeSupported(MixedLightingMode mixedMode) { }

	[Address(RVA = "0x1A69AD8", Offset = "0x1A69AD8", Length = "0x108")]
	[RequiredByNativeCode]
	[Token(Token = "0x600124E")]
	internal static void IsMixedLightingModeSupportedByRef(MixedLightingMode mixedMode, IntPtr isSupportedPtr) { }

	[Address(RVA = "0x1A69DF0", Offset = "0x1A69DF0", Length = "0x78")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001253")]
	internal static void IsUIOverlayRenderedBySRP(IntPtr isSupportedPtr) { }

	[Address(RVA = "0x1A69F58", Offset = "0x1A69F58", Length = "0x78")]
	[RequiredByNativeCode]
	[Token(Token = "0x6001256")]
	internal static void OverridesLightProbeSystem(IntPtr overridesPtr) { }

	[Address(RVA = "0x1A658B4", Offset = "0x1A658B4", Length = "0x5C")]
	[Token(Token = "0x6001242")]
	public static void set_active(SupportedRenderingFeatures value) { }

}

