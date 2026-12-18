namespace UnityEngine.Rendering;

[Token(Token = "0x2000154")]
public sealed class LensFlareDataElementSRP
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000686")]
	public LensFlareDataSRP lensFlareDataSRP; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000687")]
	public bool visible; //Field offset: 0x18
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000688")]
	public float position; //Field offset: 0x1C
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000689")]
	public Vector2 positionOffset; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400068A")]
	public float angularOffset; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400068B")]
	public Vector2 translationScale; //Field offset: 0x2C
	[FieldOffset(Offset = "0x34")]
	[Range(0, 1)]
	[Token(Token = "0x400068C")]
	public float ringThickness; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Range(-1, 1)]
	[Token(Token = "0x400068D")]
	public float hoopFactor; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400068E")]
	public float noiseAmplitude; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400068F")]
	public int noiseFrequency; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000690")]
	public float noiseSpeed; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000691")]
	public float shapeCutOffSpeed; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x4000692")]
	public float shapeCutOffRadius; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[FormerlySerializedAs("localIntensity")]
	[Min(0)]
	[SerializeField]
	[Token(Token = "0x4000693")]
	private float m_LocalIntensity; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000694")]
	public Texture lensFlareTexture; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000695")]
	public float uniformScale; //Field offset: 0x60
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000696")]
	public Vector2 sizeXY; //Field offset: 0x64
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x4000697")]
	public bool allowMultipleElement; //Field offset: 0x6C
	[FieldOffset(Offset = "0x70")]
	[FormerlySerializedAs("count")]
	[Min(1)]
	[SerializeField]
	[Token(Token = "0x4000698")]
	private int m_Count; //Field offset: 0x70
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x4000699")]
	public bool preserveAspectRatio; //Field offset: 0x74
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x400069A")]
	public float rotation; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[Token(Token = "0x400069B")]
	public SRPLensFlareColorType tintColorType; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x400069C")]
	public Color tint; //Field offset: 0x80
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400069D")]
	public TextureGradient tintGradient; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400069E")]
	public SRPLensFlareBlendMode blendMode; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x400069F")]
	public bool autoRotate; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40006A0")]
	public SRPLensFlareType flareType; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA4")]
	[Token(Token = "0x40006A1")]
	public bool modulateByLightColor; //Field offset: 0xA4
	[FieldOffset(Offset = "0xA5")]
	[SerializeField]
	[Token(Token = "0x40006A2")]
	private bool isFoldOpened; //Field offset: 0xA5
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40006A3")]
	public SRPLensFlareDistribution distribution; //Field offset: 0xA8
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x40006A4")]
	public float lengthSpread; //Field offset: 0xAC
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40006A5")]
	public AnimationCurve positionCurve; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40006A6")]
	public AnimationCurve scaleCurve; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40006A7")]
	public int seed; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40006A8")]
	public Gradient colorGradient; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[FormerlySerializedAs("intensityVariation")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40006A9")]
	private float m_IntensityVariation; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x40006AA")]
	public Vector2 positionVariation; //Field offset: 0xD4
	[FieldOffset(Offset = "0xDC")]
	[Token(Token = "0x40006AB")]
	public float scaleVariation; //Field offset: 0xDC
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40006AC")]
	public float rotationVariation; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE4")]
	[Token(Token = "0x40006AD")]
	public bool enableRadialDistortion; //Field offset: 0xE4
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40006AE")]
	public Vector2 targetSizeDistortion; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x40006AF")]
	public AnimationCurve distortionCurve; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40006B0")]
	public bool distortionRelativeToCenter; //Field offset: 0xF8
	[FieldOffset(Offset = "0xFC")]
	[FormerlySerializedAs("fallOff")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40006B1")]
	private float m_FallOff; //Field offset: 0xFC
	[FieldOffset(Offset = "0x100")]
	[FormerlySerializedAs("edgeOffset")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40006B2")]
	private float m_EdgeOffset; //Field offset: 0x100
	[FieldOffset(Offset = "0x104")]
	[FormerlySerializedAs("sideCount")]
	[Min(3)]
	[SerializeField]
	[Token(Token = "0x40006B3")]
	private int m_SideCount; //Field offset: 0x104
	[FieldOffset(Offset = "0x108")]
	[FormerlySerializedAs("sdfRoundness")]
	[Range(0, 1)]
	[SerializeField]
	[Token(Token = "0x40006B4")]
	private float m_SdfRoundness; //Field offset: 0x108
	[FieldOffset(Offset = "0x10C")]
	[Token(Token = "0x40006B5")]
	public bool inverseSDF; //Field offset: 0x10C
	[FieldOffset(Offset = "0x110")]
	[Token(Token = "0x40006B6")]
	public float uniformAngle; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[Token(Token = "0x40006B7")]
	public AnimationCurve uniformAngleCurve; //Field offset: 0x118

	[Token(Token = "0x17000134")]
	public int count
	{
		[Address(RVA = "0x192EBE0", Offset = "0x192EBE0", Length = "0x8")]
		[Token(Token = "0x6000A7E")]
		 get { } //Length: 8
		[Address(RVA = "0x192E6B8", Offset = "0x192E6B8", Length = "0x10")]
		[Token(Token = "0x6000A7F")]
		 set { } //Length: 16
	}

	[Token(Token = "0x17000137")]
	public float edgeOffset
	{
		[Address(RVA = "0x192EBF8", Offset = "0x192EBF8", Length = "0x8")]
		[Token(Token = "0x6000A84")]
		 get { } //Length: 8
		[Address(RVA = "0x192E6FC", Offset = "0x192E6FC", Length = "0x20")]
		[Token(Token = "0x6000A85")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000136")]
	public float fallOff
	{
		[Address(RVA = "0x192EBF0", Offset = "0x192EBF0", Length = "0x8")]
		[Token(Token = "0x6000A82")]
		 get { } //Length: 8
		[Address(RVA = "0x192E6DC", Offset = "0x192E6DC", Length = "0x20")]
		[Token(Token = "0x6000A83")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000135")]
	public float intensityVariation
	{
		[Address(RVA = "0x192EBE8", Offset = "0x192EBE8", Length = "0x8")]
		[Token(Token = "0x6000A80")]
		 get { } //Length: 8
		[Address(RVA = "0x192E6C8", Offset = "0x192E6C8", Length = "0x14")]
		[Token(Token = "0x6000A81")]
		 set { } //Length: 20
	}

	[Token(Token = "0x17000133")]
	public float localIntensity
	{
		[Address(RVA = "0x192EBD8", Offset = "0x192EBD8", Length = "0x8")]
		[Token(Token = "0x6000A7C")]
		 get { } //Length: 8
		[Address(RVA = "0x192E6A4", Offset = "0x192E6A4", Length = "0x14")]
		[Token(Token = "0x6000A7D")]
		 set { } //Length: 20
	}

	[Token(Token = "0x17000139")]
	public float sdfRoundness
	{
		[Address(RVA = "0x192EC08", Offset = "0x192EC08", Length = "0x8")]
		[Token(Token = "0x6000A88")]
		 get { } //Length: 8
		[Address(RVA = "0x192E71C", Offset = "0x192E71C", Length = "0x20")]
		[Token(Token = "0x6000A89")]
		 set { } //Length: 32
	}

	[Token(Token = "0x17000138")]
	public int sideCount
	{
		[Address(RVA = "0x192EC00", Offset = "0x192EC00", Length = "0x8")]
		[Token(Token = "0x6000A86")]
		 get { } //Length: 8
		[Address(RVA = "0x192E73C", Offset = "0x192E73C", Length = "0x14")]
		[Token(Token = "0x6000A87")]
		 set { } //Length: 20
	}

	[Address(RVA = "0x192DF34", Offset = "0x192DF34", Length = "0x770")]
	[Token(Token = "0x6000A7A")]
	public LensFlareDataElementSRP() { }

	[Address(RVA = "0x192E750", Offset = "0x192E750", Length = "0x488")]
	[Token(Token = "0x6000A7B")]
	public LensFlareDataElementSRP Clone() { }

	[Address(RVA = "0x192EBE0", Offset = "0x192EBE0", Length = "0x8")]
	[Token(Token = "0x6000A7E")]
	public int get_count() { }

	[Address(RVA = "0x192EBF8", Offset = "0x192EBF8", Length = "0x8")]
	[Token(Token = "0x6000A84")]
	public float get_edgeOffset() { }

	[Address(RVA = "0x192EBF0", Offset = "0x192EBF0", Length = "0x8")]
	[Token(Token = "0x6000A82")]
	public float get_fallOff() { }

	[Address(RVA = "0x192EBE8", Offset = "0x192EBE8", Length = "0x8")]
	[Token(Token = "0x6000A80")]
	public float get_intensityVariation() { }

	[Address(RVA = "0x192EBD8", Offset = "0x192EBD8", Length = "0x8")]
	[Token(Token = "0x6000A7C")]
	public float get_localIntensity() { }

	[Address(RVA = "0x192EC08", Offset = "0x192EC08", Length = "0x8")]
	[Token(Token = "0x6000A88")]
	public float get_sdfRoundness() { }

	[Address(RVA = "0x192EC00", Offset = "0x192EC00", Length = "0x8")]
	[Token(Token = "0x6000A86")]
	public int get_sideCount() { }

	[Address(RVA = "0x192E6B8", Offset = "0x192E6B8", Length = "0x10")]
	[Token(Token = "0x6000A7F")]
	public void set_count(int value) { }

	[Address(RVA = "0x192E6FC", Offset = "0x192E6FC", Length = "0x20")]
	[Token(Token = "0x6000A85")]
	public void set_edgeOffset(float value) { }

	[Address(RVA = "0x192E6DC", Offset = "0x192E6DC", Length = "0x20")]
	[Token(Token = "0x6000A83")]
	public void set_fallOff(float value) { }

	[Address(RVA = "0x192E6C8", Offset = "0x192E6C8", Length = "0x14")]
	[Token(Token = "0x6000A81")]
	public void set_intensityVariation(float value) { }

	[Address(RVA = "0x192E6A4", Offset = "0x192E6A4", Length = "0x14")]
	[Token(Token = "0x6000A7D")]
	public void set_localIntensity(float value) { }

	[Address(RVA = "0x192E71C", Offset = "0x192E71C", Length = "0x20")]
	[Token(Token = "0x6000A89")]
	public void set_sdfRoundness(float value) { }

	[Address(RVA = "0x192E73C", Offset = "0x192E73C", Length = "0x14")]
	[Token(Token = "0x6000A87")]
	public void set_sideCount(int value) { }

}

