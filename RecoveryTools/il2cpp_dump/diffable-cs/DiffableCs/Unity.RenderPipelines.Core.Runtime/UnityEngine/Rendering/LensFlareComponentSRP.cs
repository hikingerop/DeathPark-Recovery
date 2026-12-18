namespace UnityEngine.Rendering;

[AddComponentMenu("Rendering/Lens Flare (SRP)")]
[ExecuteAlways]
[Token(Token = "0x200014E")]
public sealed class LensFlareComponentSRP : MonoBehaviour
{
	[Token(Token = "0x200014F")]
	private enum Version
	{
		Initial = 0,
	}

	[Token(Token = "0x400066E")]
	private static float sCelestialAngularRadius; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x400065B")]
	private LensFlareDataSRP m_LensFlareData; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x400065C")]
	private Version version; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Min(0)]
	[Token(Token = "0x400065D")]
	public float intensity; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Min(1E-05)]
	[Token(Token = "0x400065E")]
	public float maxAttenuationDistance; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Min(1E-05)]
	[Token(Token = "0x400065F")]
	public float maxAttenuationScale; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000660")]
	public AnimationCurve distanceAttenuationCurve; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000661")]
	public AnimationCurve scaleByDistanceCurve; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000662")]
	public bool attenuationByLightShape; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000663")]
	public AnimationCurve radialScreenAttenuationCurve; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000664")]
	public bool useOcclusion; //Field offset: 0x58
	[FieldOffset(Offset = "0x59")]
	[Obsolete("Replaced by environmentOcclusion.")]
	[Token(Token = "0x4000665")]
	public bool useBackgroundCloudOcclusion; //Field offset: 0x59
	[FieldOffset(Offset = "0x5A")]
	[FormerlySerializedAs("volumetricCloudOcclusion")]
	[FormerlySerializedAs("useFogOpacityOcclusion")]
	[Token(Token = "0x4000666")]
	public bool environmentOcclusion; //Field offset: 0x5A
	[FieldOffset(Offset = "0x5B")]
	[Obsolete("Replaced by environmentOcclusion.")]
	[Token(Token = "0x4000667")]
	public bool useWaterOcclusion; //Field offset: 0x5B
	[FieldOffset(Offset = "0x5C")]
	[Min(0)]
	[Token(Token = "0x4000668")]
	public float occlusionRadius; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Range(1, 64)]
	[Token(Token = "0x4000669")]
	public uint sampleCount; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x400066A")]
	public float occlusionOffset; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Min(0)]
	[Token(Token = "0x400066B")]
	public float scale; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x400066C")]
	public bool allowOffScreen; //Field offset: 0x6C
	[FieldOffset(Offset = "0x6D")]
	[Obsolete("Please use environmentOcclusion instead.")]
	[Token(Token = "0x400066D")]
	public bool volumetricCloudOcclusion; //Field offset: 0x6D
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400066F")]
	public TextureCurve occlusionRemapCurve; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000670")]
	public Light lightOverride; //Field offset: 0x78

	[Token(Token = "0x17000132")]
	public LensFlareDataSRP lensFlareData
	{
		[Address(RVA = "0x192D89C", Offset = "0x192D89C", Length = "0x8")]
		[Token(Token = "0x6000A70")]
		 get { } //Length: 8
		[Address(RVA = "0x192D8A4", Offset = "0x192D8A4", Length = "0x8")]
		[Token(Token = "0x6000A71")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x192DEE4", Offset = "0x192DEE4", Length = "0x50")]
	[Token(Token = "0x6000A79")]
	private static LensFlareComponentSRP() { }

	[Address(RVA = "0x192DBA8", Offset = "0x192DBA8", Length = "0x33C")]
	[Token(Token = "0x6000A78")]
	public LensFlareComponentSRP() { }

	[Address(RVA = "0x192DA58", Offset = "0x192DA58", Length = "0x4")]
	[Token(Token = "0x6000A73")]
	private void Awake() { }

	[Address(RVA = "0x192D990", Offset = "0x192D990", Length = "0xC8")]
	[Token(Token = "0x6000A72")]
	public float celestialProjectedOcclusionRadius(Camera mainCam) { }

	[Address(RVA = "0x192D89C", Offset = "0x192D89C", Length = "0x8")]
	[Token(Token = "0x6000A70")]
	public LensFlareDataSRP get_lensFlareData() { }

	[Address(RVA = "0x192DB90", Offset = "0x192DB90", Length = "0x18")]
	[Token(Token = "0x6000A77")]
	private void OnDestroy() { }

	[Address(RVA = "0x192DB28", Offset = "0x192DB28", Length = "0x68")]
	[Token(Token = "0x6000A75")]
	private void OnDisable() { }

	[Address(RVA = "0x192DA5C", Offset = "0x192DA5C", Length = "0xCC")]
	[Token(Token = "0x6000A74")]
	private void OnEnable() { }

	[Address(RVA = "0x192D8AC", Offset = "0x192D8AC", Length = "0xE4")]
	[Token(Token = "0x6000A76")]
	private void OnValidate() { }

	[Address(RVA = "0x192D8A4", Offset = "0x192D8A4", Length = "0x8")]
	[Token(Token = "0x6000A71")]
	public void set_lensFlareData(LensFlareDataSRP value) { }

}

