namespace UnityEngine.Rendering;

[Token(Token = "0x2000149")]
public sealed class LensFlareCommonSRP
{
	[CompilerGenerated]
	[Token(Token = "0x200014B")]
	private sealed class <>c__DisplayClass50_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000651")]
		public LensFlareComponentSRP newData; //Field offset: 0x10

		[Address(RVA = "0x192D7AC", Offset = "0x192D7AC", Length = "0x8")]
		[Token(Token = "0x6000A6C")]
		public <>c__DisplayClass50_0() { }

		[Address(RVA = "0x192D7B4", Offset = "0x192D7B4", Length = "0x70")]
		[Token(Token = "0x6000A6D")]
		internal bool <AddData>b__0(LensFlareCompInfo x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200014C")]
	private sealed class <>c__DisplayClass51_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000652")]
		public LensFlareComponentSRP data; //Field offset: 0x10

		[Address(RVA = "0x192D824", Offset = "0x192D824", Length = "0x8")]
		[Token(Token = "0x6000A6E")]
		public <>c__DisplayClass51_0() { }

		[Address(RVA = "0x192D82C", Offset = "0x192D82C", Length = "0x70")]
		[Token(Token = "0x6000A6F")]
		internal bool <RemoveData>b__0(LensFlareCompInfo x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200014D")]
	private struct <>c__DisplayClass74_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000653")]
		public Vector2 screenPos; //Field offset: 0x0
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000654")]
		public float position; //Field offset: 0x8
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000655")]
		public float globalCos0; //Field offset: 0xC
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000656")]
		public float globalSin0; //Field offset: 0x10
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000657")]
		public Vector2 vScreenRatio; //Field offset: 0x14
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000658")]
		public LensFlareDataElementSRP element; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000659")]
		public float combinedScale; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400065A")]
		public float usedAspectRatio; //Field offset: 0x2C

	}

	[Token(Token = "0x200014A")]
	public class LensFlareCompInfo
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400064F")]
		internal int index; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000650")]
		internal LensFlareComponentSRP comp; //Field offset: 0x18

		[Address(RVA = "0x192D77C", Offset = "0x192D77C", Length = "0x30")]
		[Token(Token = "0x6000A6B")]
		internal LensFlareCompInfo(int idx, LensFlareComponentSRP cmp) { }

	}

	[Token(Token = "0x4000629")]
	private static LensFlareCommonSRP m_Instance; //Field offset: 0x0
	[Token(Token = "0x400062A")]
	private static readonly object m_Padlock; //Field offset: 0x8
	[Token(Token = "0x400062B")]
	private static List<LensFlareCompInfo> m_Data; //Field offset: 0x10
	[Token(Token = "0x400062C")]
	private static List<Int32> m_AvailableIndicies; //Field offset: 0x18
	[Token(Token = "0x400062D")]
	public static int maxLensFlareWithOcclusion; //Field offset: 0x20
	[Token(Token = "0x400062E")]
	public static int maxLensFlareWithOcclusionTemporalSample; //Field offset: 0x24
	[Token(Token = "0x400062F")]
	public static int mergeNeeded; //Field offset: 0x28
	[Token(Token = "0x4000630")]
	public static RTHandle occlusionRT; //Field offset: 0x30
	[Token(Token = "0x4000631")]
	private static int frameIdx; //Field offset: 0x38
	[Token(Token = "0x4000632")]
	internal static readonly int _FlareOcclusionPermutation; //Field offset: 0x3C
	[Token(Token = "0x4000633")]
	internal static readonly int _FlareOcclusionRemapTex; //Field offset: 0x40
	[Token(Token = "0x4000634")]
	internal static readonly int _FlareOcclusionTex; //Field offset: 0x44
	[Token(Token = "0x4000635")]
	internal static readonly int _FlareOcclusionIndex; //Field offset: 0x48
	[Token(Token = "0x4000636")]
	internal static readonly int _FlareCloudOpacity; //Field offset: 0x4C
	[Token(Token = "0x4000637")]
	internal static readonly int _FlareSunOcclusionTex; //Field offset: 0x50
	[Token(Token = "0x4000638")]
	internal static readonly int _FlareTex; //Field offset: 0x54
	[Token(Token = "0x4000639")]
	internal static readonly int _FlareColorValue; //Field offset: 0x58
	[Token(Token = "0x400063A")]
	internal static readonly int _FlareData0; //Field offset: 0x5C
	[Token(Token = "0x400063B")]
	internal static readonly int _FlareData1; //Field offset: 0x60
	[Token(Token = "0x400063C")]
	internal static readonly int _FlareData2; //Field offset: 0x64
	[Token(Token = "0x400063D")]
	internal static readonly int _FlareData3; //Field offset: 0x68
	[Token(Token = "0x400063E")]
	internal static readonly int _FlareData4; //Field offset: 0x6C
	[Token(Token = "0x400063F")]
	internal static readonly int _FlareData5; //Field offset: 0x70
	[Token(Token = "0x4000640")]
	internal static readonly int _FlareRadialTint; //Field offset: 0x74
	[Token(Token = "0x4000641")]
	internal static readonly int _ViewId; //Field offset: 0x78
	[Token(Token = "0x4000642")]
	internal static readonly int _LensFlareScreenSpaceBloomMipTexture; //Field offset: 0x7C
	[Token(Token = "0x4000643")]
	internal static readonly int _LensFlareScreenSpaceResultTexture; //Field offset: 0x80
	[Token(Token = "0x4000644")]
	internal static readonly int _LensFlareScreenSpaceSpectralLut; //Field offset: 0x84
	[Token(Token = "0x4000645")]
	internal static readonly int _LensFlareScreenSpaceStreakTex; //Field offset: 0x88
	[Token(Token = "0x4000646")]
	internal static readonly int _LensFlareScreenSpaceMipLevel; //Field offset: 0x8C
	[Token(Token = "0x4000647")]
	internal static readonly int _LensFlareScreenSpaceTintColor; //Field offset: 0x90
	[Token(Token = "0x4000648")]
	internal static readonly int _LensFlareScreenSpaceParams1; //Field offset: 0x94
	[Token(Token = "0x4000649")]
	internal static readonly int _LensFlareScreenSpaceParams2; //Field offset: 0x98
	[Token(Token = "0x400064A")]
	internal static readonly int _LensFlareScreenSpaceParams3; //Field offset: 0x9C
	[Token(Token = "0x400064B")]
	internal static readonly int _LensFlareScreenSpaceParams4; //Field offset: 0xA0
	[Token(Token = "0x400064C")]
	internal static readonly int _LensFlareScreenSpaceParams5; //Field offset: 0xA4
	[Token(Token = "0x400064D")]
	private static readonly bool s_SupportsLensFlare16bitsFormat; //Field offset: 0xA8
	[Token(Token = "0x400064E")]
	private static readonly bool s_SupportsLensFlare32bitsFormat; //Field offset: 0xA9

	[Token(Token = "0x17000131")]
	private List<LensFlareCompInfo> Data
	{
		[Address(RVA = "0x19265A0", Offset = "0x19265A0", Length = "0x58")]
		[Token(Token = "0x6000A3D")]
		private get { } //Length: 88
	}

	[Token(Token = "0x17000130")]
	public static LensFlareCommonSRP Instance
	{
		[Address(RVA = "0x1926418", Offset = "0x1926418", Length = "0x188")]
		[Token(Token = "0x6000A3C")]
		 get { } //Length: 392
	}

	[Address(RVA = "0x192D090", Offset = "0x192D090", Length = "0x694")]
	[Token(Token = "0x6000A65")]
	private static LensFlareCommonSRP() { }

	[Address(RVA = "0x192604C", Offset = "0x192604C", Length = "0x8")]
	[Token(Token = "0x6000A37")]
	private LensFlareCommonSRP() { }

	[Address(RVA = "0x192AAF0", Offset = "0x192AAF0", Length = "0x1AC")]
	[CompilerGenerated]
	[Token(Token = "0x6000A69")]
	internal static Vector2 <ProcessLensFlareSRPElementsSingle>g__ComputeLocalSize|74_0(Vector2 rayOff, Vector2 rayOff0, Vector2 curSize, AnimationCurve distortionCurve, ref <>c__DisplayClass74_0 unnamed_param_4) { }

	[Address(RVA = "0x192AC9C", Offset = "0x192AC9C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000A6A")]
	internal static float <ProcessLensFlareSRPElementsSingle>g__RandomRange|74_1(float min, float max) { }

	[Address(RVA = "0x1926F4C", Offset = "0x1926F4C", Length = "0x2E4")]
	[CompilerGenerated]
	[Token(Token = "0x6000A68")]
	internal static float <ShapeAttenuationAreaTubeLight>g__DiffLineIntegral|57_2(Vector3 p1, Vector3 p2) { }

	[Address(RVA = "0x192D724", Offset = "0x192D724", Length = "0x40")]
	[CompilerGenerated]
	[Token(Token = "0x6000A66")]
	internal static float <ShapeAttenuationAreaTubeLight>g__Fpo|57_0(float d, float l) { }

	[Address(RVA = "0x192D764", Offset = "0x192D764", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6000A67")]
	internal static float <ShapeAttenuationAreaTubeLight>g__Fwt|57_1(float d, float l) { }

	[Address(RVA = "0x19267A0", Offset = "0x19267A0", Length = "0x198")]
	[Token(Token = "0x6000A40")]
	public void AddData(LensFlareComponentSRP newData) { }

	[Address(RVA = "0x192CF98", Offset = "0x192CF98", Length = "0xC4")]
	[Token(Token = "0x6000A63")]
	private static Vector2 CalcCropExtents(float actualWidth, float actualHeight, float fieldOfView, float d) { }

	[Address(RVA = "0x192CF54", Offset = "0x192CF54", Length = "0x44")]
	[Token(Token = "0x6000A62")]
	private static Vector2 CalcViewExtents(float actualWidth, float actualHeight, float fieldOfView) { }

	[Address(RVA = "0x1928160", Offset = "0x1928160", Length = "0xFBC")]
	[Token(Token = "0x6000A57")]
	public static void ComputeOcclusion(Material lensFlareShader, Camera cam, XRPass xr, int xrIndex, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Vector3 cameraPositionWS, Matrix4x4 viewProjMatrix, CommandBuffer cmd, bool taaEnabled, bool hasCloudLayer, Texture cloudOpacityTexture, Texture sunOcclusionTexture) { }

	[Address(RVA = "0x1927ED4", Offset = "0x1927ED4", Length = "0x138")]
	[Obsolete("Use ComputeOcclusion without _FlareOcclusionTex.._FlareData4 parameters.")]
	[Token(Token = "0x6000A55")]
	public static void ComputeOcclusion(Material lensFlareShader, Camera cam, XRPass xr, int xrIndex, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Vector3 cameraPositionWS, Matrix4x4 viewProjMatrix, CommandBuffer cmd, bool taaEnabled, bool hasCloudLayer, Texture cloudOpacityTexture, Texture sunOcclusionTexture, int _FlareOcclusionTex, int _FlareCloudOpacity, int _FlareOcclusionIndex, int _FlareTex, int _FlareColorValue, int _FlareSunOcclusionTex, int _FlareData0, int _FlareData1, int _FlareData2, int _FlareData3, int _FlareData4) { }

	[Address(RVA = "0x192800C", Offset = "0x192800C", Length = "0x154")]
	[Token(Token = "0x6000A54")]
	public static void ComputeOcclusion(Material lensFlareShader, Camera cam, XRPass xr, int xrIndex, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Vector3 cameraPositionWS, Matrix4x4 viewProjMatrix, UnsafeCommandBuffer cmd, bool taaEnabled, bool hasCloudLayer, Texture cloudOpacityTexture, Texture sunOcclusionTexture) { }

	[Address(RVA = "0x1927D78", Offset = "0x1927D78", Length = "0x15C")]
	[Obsolete("Use ComputeOcclusion without _FlareOcclusionTex.._FlareData4 parameters.")]
	[Token(Token = "0x6000A53")]
	public static void ComputeOcclusion(Material lensFlareShader, Camera cam, XRPass xr, int xrIndex, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Vector3 cameraPositionWS, Matrix4x4 viewProjMatrix, UnsafeCommandBuffer cmd, bool taaEnabled, bool hasCloudLayer, Texture cloudOpacityTexture, Texture sunOcclusionTexture, int _FlareOcclusionTex, int _FlareCloudOpacity, int _FlareOcclusionIndex, int _FlareTex, int _FlareColorValue, int _FlareSunOcclusionTex, int _FlareData0, int _FlareData1, int _FlareData2, int _FlareData3, int _FlareData4) { }

	[Address(RVA = "0x1926350", Offset = "0x1926350", Length = "0xC8")]
	[Token(Token = "0x6000A3B")]
	public static void Dispose() { }

	[Address(RVA = "0x192AEB4", Offset = "0x192AEB4", Length = "0x1C0")]
	[Token(Token = "0x6000A5B")]
	public static void DoLensFlareDataDrivenCommon(Material lensFlareShader, Camera cam, Rect viewport, XRPass xr, int xrIndex, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Vector3 cameraPositionWS, Matrix4x4 viewProjMatrix, UnsafeCommandBuffer cmd, bool taaEnabled, bool hasCloudLayer, Texture cloudOpacityTexture, Texture sunOcclusionTexture, RenderTargetIdentifier colorBuffer, Func<Light, Camera, Vector3, Single> GetLensFlareLightAttenuation, bool debugView) { }

	[Address(RVA = "0x192ACA4", Offset = "0x192ACA4", Length = "0x210")]
	[Obsolete("Use DoLensFlareDataDrivenCommon without _FlareOcclusionRemapTex.._FlareData4 parameters.")]
	[Token(Token = "0x6000A5A")]
	public static void DoLensFlareDataDrivenCommon(Material lensFlareShader, Camera cam, Rect viewport, XRPass xr, int xrIndex, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Vector3 cameraPositionWS, Matrix4x4 viewProjMatrix, UnsafeCommandBuffer cmd, bool taaEnabled, bool hasCloudLayer, Texture cloudOpacityTexture, Texture sunOcclusionTexture, RenderTargetIdentifier colorBuffer, Func<Light, Camera, Vector3, Single> GetLensFlareLightAttenuation, int _FlareOcclusionRemapTex, int _FlareOcclusionTex, int _FlareOcclusionIndex, int _FlareCloudOpacity, int _FlareSunOcclusionTex, int _FlareTex, int _FlareColorValue, int _FlareData0, int _FlareData1, int _FlareData2, int _FlareData3, int _FlareData4, bool debugView) { }

	[Address(RVA = "0x192BFE8", Offset = "0x192BFE8", Length = "0x1A8")]
	[Obsolete("Use DoLensFlareDataDrivenCommon without _FlareOcclusionRemapTex.._FlareData4 parameters.")]
	[Token(Token = "0x6000A5C")]
	public static void DoLensFlareDataDrivenCommon(Material lensFlareShader, Camera cam, Rect viewport, XRPass xr, int xrIndex, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Vector3 cameraPositionWS, Matrix4x4 viewProjMatrix, CommandBuffer cmd, bool taaEnabled, bool hasCloudLayer, Texture cloudOpacityTexture, Texture sunOcclusionTexture, RenderTargetIdentifier colorBuffer, Func<Light, Camera, Vector3, Single> GetLensFlareLightAttenuation, int _FlareOcclusionRemapTex, int _FlareOcclusionTex, int _FlareOcclusionIndex, int _FlareCloudOpacity, int _FlareSunOcclusionTex, int _FlareTex, int _FlareColorValue, int _FlareData0, int _FlareData1, int _FlareData2, int _FlareData3, int _FlareData4, bool debugView) { }

	[Address(RVA = "0x192B074", Offset = "0x192B074", Length = "0xF74")]
	[Token(Token = "0x6000A5D")]
	public static void DoLensFlareDataDrivenCommon(Material lensFlareShader, Camera cam, Rect viewport, XRPass xr, int xrIndex, float actualWidth, float actualHeight, bool usePanini, float paniniDistance, float paniniCropToFit, bool isCameraRelative, Vector3 cameraPositionWS, Matrix4x4 viewProjMatrix, CommandBuffer cmd, bool taaEnabled, bool hasCloudLayer, Texture cloudOpacityTexture, Texture sunOcclusionTexture, RenderTargetIdentifier colorBuffer, Func<Light, Camera, Vector3, Single> GetLensFlareLightAttenuation, bool debugView) { }

	[Address(RVA = "0x192C3DC", Offset = "0x192C3DC", Length = "0x910")]
	[Token(Token = "0x6000A60")]
	public static void DoLensFlareScreenSpaceCommon(Material lensFlareShader, Camera cam, float actualWidth, float actualHeight, Color tintColor, Texture originalBloomTexture, Texture bloomMipTexture, Texture spectralLut, Texture streakTextureTmp, Texture streakTextureTmp2, Vector4 parameters1, Vector4 parameters2, Vector4 parameters3, Vector4 parameters4, Vector4 parameters5, CommandBuffer cmd, RTHandle result, bool debugView) { }

	[Address(RVA = "0x192CCEC", Offset = "0x192CCEC", Length = "0x268")]
	[Obsolete("Use DoLensFlareScreenSpaceCommon without _Shader IDs parameters.")]
	[Token(Token = "0x6000A5F")]
	public static void DoLensFlareScreenSpaceCommon(Material lensFlareShader, Camera cam, float actualWidth, float actualHeight, Color tintColor, Texture originalBloomTexture, Texture bloomMipTexture, Texture spectralLut, Texture streakTextureTmp, Texture streakTextureTmp2, Vector4 parameters1, Vector4 parameters2, Vector4 parameters3, Vector4 parameters4, Vector4 parameters5, CommandBuffer cmd, RTHandle result, int _LensFlareScreenSpaceBloomMipTexture, int _LensFlareScreenSpaceResultTexture, int _LensFlareScreenSpaceSpectralLut, int _LensFlareScreenSpaceStreakTex, int _LensFlareScreenSpaceMipLevel, int _LensFlareScreenSpaceTintColor, int _LensFlareScreenSpaceParams1, int _LensFlareScreenSpaceParams2, int _LensFlareScreenSpaceParams3, int _LensFlareScreenSpaceParams4, int _LensFlareScreenSpaceParams5, bool debugView) { }

	[Address(RVA = "0x192C190", Offset = "0x192C190", Length = "0x24C")]
	[Token(Token = "0x6000A5E")]
	public static void DoLensFlareScreenSpaceCommon(Material lensFlareShader, Camera cam, float actualWidth, float actualHeight, Color tintColor, Texture originalBloomTexture, Texture bloomMipTexture, Texture spectralLut, Texture streakTextureTmp, Texture streakTextureTmp2, Vector4 parameters1, Vector4 parameters2, Vector4 parameters3, Vector4 parameters4, Vector4 parameters5, UnsafeCommandBuffer cmd, RTHandle result, bool debugView) { }

	[Address(RVA = "0x1929154", Offset = "0x1929154", Length = "0x16C")]
	[Token(Token = "0x6000A61")]
	private static Vector2 DoPaniniProjection(Vector2 screenPos, float actualWidth, float actualHeight, float fieldOfView, float paniniProjectionCropToFit, float paniniProjectionDistance) { }

	[Address(RVA = "0x192911C", Offset = "0x192911C", Length = "0x38")]
	[Token(Token = "0x6000A56")]
	private static bool ForceSingleElement(LensFlareDataElementSRP element) { }

	[Address(RVA = "0x19265A0", Offset = "0x19265A0", Length = "0x58")]
	[Token(Token = "0x6000A3D")]
	private List<LensFlareCompInfo> get_Data() { }

	[Address(RVA = "0x1926418", Offset = "0x1926418", Length = "0x188")]
	[Token(Token = "0x6000A3C")]
	public static LensFlareCommonSRP get_Instance() { }

	[Address(RVA = "0x19274A4", Offset = "0x19274A4", Length = "0x1F4")]
	[Token(Token = "0x6000A4C")]
	public static Vector4 GetFlareData0(Vector2 screenPos, Vector2 translationScale, Vector2 rayOff0, Vector2 vLocalScreenRatio, float angleDeg, float position, float angularOffset, Vector2 positionOffset, bool autoRotate) { }

	[Address(RVA = "0x1927698", Offset = "0x1927698", Length = "0x34")]
	[Token(Token = "0x6000A4D")]
	private static Vector2 GetLensFlareRayOffset(Vector2 screenPos, float position, float globalCos0, float globalSin0, Vector2 vAspectRatio) { }

	[Address(RVA = "0x192667C", Offset = "0x192667C", Length = "0x124")]
	[Token(Token = "0x6000A3F")]
	private int GetNextAvailableIndex() { }

	[Address(RVA = "0x1926118", Offset = "0x1926118", Length = "0x68")]
	[Token(Token = "0x6000A39")]
	private static GraphicsFormat GetOcclusionRTFormat() { }

	[Address(RVA = "0x1926180", Offset = "0x1926180", Length = "0x1D0")]
	[Token(Token = "0x6000A3A")]
	public static void Initialize() { }

	[Address(RVA = "0x1927974", Offset = "0x1927974", Length = "0x2F0")]
	[Token(Token = "0x6000A51")]
	public static bool IsCloudLayerOpacityNeeded(Camera cam) { }

	[Address(RVA = "0x19265F8", Offset = "0x19265F8", Length = "0x84")]
	[Token(Token = "0x6000A3E")]
	public bool IsEmpty() { }

	[Address(RVA = "0x1927380", Offset = "0x1927380", Length = "0x124")]
	[Token(Token = "0x6000A4B")]
	private static bool IsLensFlareSRPHidden(Camera cam, LensFlareComponentSRP comp, LensFlareDataSRP data) { }

	[Address(RVA = "0x1926054", Offset = "0x1926054", Length = "0xC4")]
	[Token(Token = "0x6000A38")]
	public static bool IsOcclusionRTCompatible() { }

	[Address(RVA = "0x192D05C", Offset = "0x192D05C", Length = "0x34")]
	[Token(Token = "0x6000A64")]
	private static Vector2 Panini_Generic_Inv(Vector2 projPos, float d) { }

	[Address(RVA = "0x192A924", Offset = "0x192A924", Length = "0x1CC")]
	[Token(Token = "0x6000A59")]
	private static void ProcessLensFlareSRPElements(ref LensFlareDataElementSRP[] elements, CommandBuffer cmd, Color globalColorModulation, Light light, float compIntensity, float scale, Material lensFlareShader, Vector2 screenPos, bool compAllowOffScreen, Vector2 vScreenRatio, Vector4 flareData1, bool preview, int depth) { }

	[Address(RVA = "0x19292C0", Offset = "0x19292C0", Length = "0x1664")]
	[Token(Token = "0x6000A58")]
	public static void ProcessLensFlareSRPElementsSingle(LensFlareDataElementSRP element, CommandBuffer cmd, Color globalColorModulation, Light light, float compIntensity, float scale, Material lensFlareShader, Vector2 screenPos, bool compAllowOffScreen, Vector2 vScreenRatio, Vector4 flareData1, bool preview, int depth) { }

	[Address(RVA = "0x1926938", Offset = "0x1926938", Length = "0x230")]
	[Token(Token = "0x6000A41")]
	public void RemoveData(LensFlareComponentSRP data) { }

	[Address(RVA = "0x1927C64", Offset = "0x1927C64", Length = "0x114")]
	[Token(Token = "0x6000A52")]
	private static void SetOcclusionPermutation(CommandBuffer cmd, bool useFogOpacityOcclusion, int _FlareSunOcclusionTex, Texture sunOcclusionTexture) { }

	[Address(RVA = "0x1927230", Offset = "0x1927230", Length = "0x20")]
	[Token(Token = "0x6000A48")]
	private static float ShapeAttenuateForwardLight(Vector3 forward, Vector3 wo) { }

	[Address(RVA = "0x19272E8", Offset = "0x19272E8", Length = "0x98")]
	[Token(Token = "0x6000A4A")]
	public static float ShapeAttenuationAreaDiscLight(Vector3 forward, Vector3 wo) { }

	[Address(RVA = "0x1927250", Offset = "0x1927250", Length = "0x98")]
	[Token(Token = "0x6000A49")]
	public static float ShapeAttenuationAreaRectangleLight(Vector3 forward, Vector3 wo) { }

	[Address(RVA = "0x1926D1C", Offset = "0x1926D1C", Length = "0x230")]
	[Token(Token = "0x6000A47")]
	public static float ShapeAttenuationAreaTubeLight(Vector3 lightPositionWS, Vector3 lightSide, float lightWidth, Camera cam) { }

	[Address(RVA = "0x1926B70", Offset = "0x1926B70", Length = "0x20")]
	[Token(Token = "0x6000A43")]
	public static float ShapeAttenuationDirLight(Vector3 forward, Vector3 wo) { }

	[Address(RVA = "0x1926B68", Offset = "0x1926B68", Length = "0x8")]
	[Token(Token = "0x6000A42")]
	public static float ShapeAttenuationPointLight() { }

	[Address(RVA = "0x1926C44", Offset = "0x1926C44", Length = "0x30")]
	[Token(Token = "0x6000A45")]
	public static float ShapeAttenuationSpotBoxLight(Vector3 forward, Vector3 wo) { }

	[Address(RVA = "0x1926B90", Offset = "0x1926B90", Length = "0xB4")]
	[Token(Token = "0x6000A44")]
	public static float ShapeAttenuationSpotConeLight(Vector3 forward, Vector3 wo, float spotAngle, float innerSpotPercent01) { }

	[Address(RVA = "0x1926C74", Offset = "0x1926C74", Length = "0xA8")]
	[Token(Token = "0x6000A46")]
	public static float ShapeAttenuationSpotPyramidLight(Vector3 forward, Vector3 wo) { }

	[Address(RVA = "0x19276CC", Offset = "0x19276CC", Length = "0x144")]
	[Token(Token = "0x6000A4E")]
	private static Vector3 WorldToViewport(Camera camera, bool isLocalLight, bool isCameraRelative, Matrix4x4 viewProjMatrix, Vector3 positionWS) { }

	[Address(RVA = "0x192788C", Offset = "0x192788C", Length = "0xE8")]
	[Token(Token = "0x6000A50")]
	private static Vector3 WorldToViewportDistance(Camera cam, Vector3 positionWS) { }

	[Address(RVA = "0x1927810", Offset = "0x1927810", Length = "0x7C")]
	[Token(Token = "0x6000A4F")]
	private static Vector3 WorldToViewportLocal(bool isCameraRelative, Matrix4x4 viewProjMatrix, Vector3 cameraPosWS, Vector3 positionWS) { }

}

