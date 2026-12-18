namespace UnityEngine.Timeline;

[Token(Token = "0x2000018")]
public class TimelineClip : ICurvesOwner, ISerializationCallbackReceiver
{
	[Token(Token = "0x200001C")]
	internal enum BlendCurveMode
	{
		Auto = 0,
		Manual = 1,
	}

	[Token(Token = "0x200001B")]
	internal enum ClipExtrapolation
	{
		None = 0,
		Hold = 1,
		Loop = 2,
		PingPong = 3,
		Continue = 4,
	}

	[Token(Token = "0x200001A")]
	private static class TimelineClipUpgrade
	{

		[Address(RVA = "0x19AB020", Offset = "0x19AB020", Length = "0x38")]
		[Token(Token = "0x6000108")]
		public static void UpgradeClipInFromGlobalToLocal(TimelineClip clip) { }

	}

	[Token(Token = "0x2000019")]
	private enum Versions
	{
		Initial = 0,
		ClipInFromGlobalToLocal = 1,
	}

	[Token(Token = "0x4000060")]
	private const int k_LatestVersion = 1; //Field offset: 0x0
	[Token(Token = "0x4000062")]
	public static readonly ClipCaps kDefaultClipCaps; //Field offset: 0x0
	[Token(Token = "0x4000063")]
	public static readonly float kDefaultClipDurationInSeconds; //Field offset: 0x4
	[Token(Token = "0x4000064")]
	public static readonly double kTimeScaleMin; //Field offset: 0x8
	[Token(Token = "0x4000065")]
	public static readonly double kTimeScaleMax; //Field offset: 0x10
	[Token(Token = "0x4000066")]
	internal static readonly string kDefaultCurvesName; //Field offset: 0x18
	[Token(Token = "0x4000067")]
	internal static readonly double kMinDuration; //Field offset: 0x20
	[Token(Token = "0x4000068")]
	internal static readonly double kMaxTimeValue; //Field offset: 0x28
	[FieldOffset(Offset = "0x10")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x4000061")]
	private int m_Version; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x4000069")]
	private double m_Start; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x400006A")]
	private double m_ClipIn; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x400006B")]
	private object m_Asset; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[FormerlySerializedAs("m_HackDuration")]
	[SerializeField]
	[Token(Token = "0x400006C")]
	private double m_Duration; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[SerializeField]
	[Token(Token = "0x400006D")]
	private double m_TimeScale; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x400006E")]
	private TrackAsset m_ParentTrack; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[SerializeField]
	[Token(Token = "0x400006F")]
	private double m_EaseInDuration; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[SerializeField]
	[Token(Token = "0x4000070")]
	private double m_EaseOutDuration; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[SerializeField]
	[Token(Token = "0x4000071")]
	private double m_BlendInDuration; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[SerializeField]
	[Token(Token = "0x4000072")]
	private double m_BlendOutDuration; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[SerializeField]
	[Token(Token = "0x4000073")]
	private AnimationCurve m_MixInCurve; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[SerializeField]
	[Token(Token = "0x4000074")]
	private AnimationCurve m_MixOutCurve; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[SerializeField]
	[Token(Token = "0x4000075")]
	private BlendCurveMode m_BlendInCurveMode; //Field offset: 0x78
	[FieldOffset(Offset = "0x7C")]
	[SerializeField]
	[Token(Token = "0x4000076")]
	private BlendCurveMode m_BlendOutCurveMode; //Field offset: 0x7C
	[FieldOffset(Offset = "0x80")]
	[SerializeField]
	[Token(Token = "0x4000077")]
	private List<String> m_ExposedParameterNames; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[SerializeField]
	[Token(Token = "0x4000078")]
	private AnimationClip m_AnimationCurves; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[SerializeField]
	[Token(Token = "0x4000079")]
	private bool m_Recordable; //Field offset: 0x90
	[FieldOffset(Offset = "0x94")]
	[SerializeField]
	[Token(Token = "0x400007A")]
	private ClipExtrapolation m_PostExtrapolationMode; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[SerializeField]
	[Token(Token = "0x400007B")]
	private ClipExtrapolation m_PreExtrapolationMode; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	[Token(Token = "0x400007C")]
	private double m_PostExtrapolationTime; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[SerializeField]
	[Token(Token = "0x400007D")]
	private double m_PreExtrapolationTime; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[SerializeField]
	[Token(Token = "0x400007E")]
	private string m_DisplayName; //Field offset: 0xB0

	[Token(Token = "0x1700005B")]
	public AnimationClip animationClip
	{
		[Address(RVA = "0x19AC8B0", Offset = "0x19AC8B0", Length = "0xF8")]
		[Token(Token = "0x60000F2")]
		 get { } //Length: 248
	}

	[Token(Token = "0x17000042")]
	public override object asset
	{
		[Address(RVA = "0x19AB90C", Offset = "0x19AB90C", Length = "0x8")]
		[Token(Token = "0x60000C3")]
		 get { } //Length: 8
		[Address(RVA = "0x19AB914", Offset = "0x19AB914", Length = "0x8")]
		[Token(Token = "0x60000C4")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004D")]
	public BlendCurveMode blendInCurveMode
	{
		[Address(RVA = "0x19ABFC8", Offset = "0x19ABFC8", Length = "0x8")]
		[Token(Token = "0x60000D7")]
		 get { } //Length: 8
		[Address(RVA = "0x19ABFD0", Offset = "0x19ABFD0", Length = "0x8")]
		[Token(Token = "0x60000D8")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004B")]
	public double blendInDuration
	{
		[Address(RVA = "0x19ABE78", Offset = "0x19ABE78", Length = "0x20")]
		[Token(Token = "0x60000D3")]
		 get { } //Length: 32
		[Address(RVA = "0x19ABE98", Offset = "0x19ABE98", Length = "0x88")]
		[Token(Token = "0x60000D4")]
		 set { } //Length: 136
	}

	[Token(Token = "0x1700004E")]
	public BlendCurveMode blendOutCurveMode
	{
		[Address(RVA = "0x19ABFD8", Offset = "0x19ABFD8", Length = "0x8")]
		[Token(Token = "0x60000D9")]
		 get { } //Length: 8
		[Address(RVA = "0x19ABFE0", Offset = "0x19ABFE0", Length = "0x8")]
		[Token(Token = "0x60000DA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700004C")]
	public double blendOutDuration
	{
		[Address(RVA = "0x19ABF20", Offset = "0x19ABF20", Length = "0x20")]
		[Token(Token = "0x60000D5")]
		 get { } //Length: 32
		[Address(RVA = "0x19ABF40", Offset = "0x19ABF40", Length = "0x88")]
		[Token(Token = "0x60000D6")]
		 set { } //Length: 136
	}

	[Token(Token = "0x1700003E")]
	public double clipAssetDuration
	{
		[Address(RVA = "0x19AB758", Offset = "0x19AB758", Length = "0xC0")]
		[Token(Token = "0x60000BE")]
		 get { } //Length: 192
	}

	[Token(Token = "0x1700005A")]
	public ClipCaps clipCaps
	{
		[Address(RVA = "0x19AB2A0", Offset = "0x19AB2A0", Length = "0xE4")]
		[Token(Token = "0x60000E9")]
		 get { } //Length: 228
	}

	[Token(Token = "0x1700003C")]
	public double clipIn
	{
		[Address(RVA = "0x19AB650", Offset = "0x19AB650", Length = "0x20")]
		[Token(Token = "0x60000BA")]
		 get { } //Length: 32
		[Address(RVA = "0x19AB670", Offset = "0x19AB670", Length = "0xD8")]
		[Token(Token = "0x60000BB")]
		 set { } //Length: 216
	}

	[Token(Token = "0x1700003F")]
	public internal override AnimationClip curves
	{
		[Address(RVA = "0x19AB818", Offset = "0x19AB818", Length = "0x8")]
		[Token(Token = "0x60000BF")]
		 get { } //Length: 8
		[Address(RVA = "0x19AB820", Offset = "0x19AB820", Length = "0x8")]
		[Token(Token = "0x60000C0")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700003D")]
	public string displayName
	{
		[Address(RVA = "0x19AB748", Offset = "0x19AB748", Length = "0x8")]
		[Token(Token = "0x60000BC")]
		 get { } //Length: 8
		[Address(RVA = "0x19AB750", Offset = "0x19AB750", Length = "0x8")]
		[Token(Token = "0x60000BD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700003A")]
	public override double duration
	{
		[Address(RVA = "0x19AB638", Offset = "0x19AB638", Length = "0x8")]
		[Token(Token = "0x60000B7")]
		 get { } //Length: 8
		[Address(RVA = "0x19A77D0", Offset = "0x19A77D0", Length = "0x118")]
		[Token(Token = "0x60000B8")]
		 set { } //Length: 280
	}

	[Token(Token = "0x17000047")]
	public double easeInDuration
	{
		[Address(RVA = "0x19ABA60", Offset = "0x19ABA60", Length = "0xBC")]
		[Token(Token = "0x60000CD")]
		 get { } //Length: 188
		[Address(RVA = "0x19ABB48", Offset = "0x19ABB48", Length = "0xF8")]
		[Token(Token = "0x60000CE")]
		 set { } //Length: 248
	}

	[Token(Token = "0x17000048")]
	public double easeOutDuration
	{
		[Address(RVA = "0x19ABC40", Offset = "0x19ABC40", Length = "0xBC")]
		[Token(Token = "0x60000CF")]
		 get { } //Length: 188
		[Address(RVA = "0x19ABD28", Offset = "0x19ABD28", Length = "0xF8")]
		[Token(Token = "0x60000D0")]
		 set { } //Length: 248
	}

	[Token(Token = "0x1700004A")]
	public double easeOutTime
	{
		[Address(RVA = "0x19ABE4C", Offset = "0x19ABE4C", Length = "0x2C")]
		[Token(Token = "0x60000D2")]
		 get { } //Length: 44
	}

	[Obsolete("Use easeOutTime instead (UnityUpgradable) -> easeOutTime", True)]
	[Token(Token = "0x17000049")]
	public double eastOutTime
	{
		[Address(RVA = "0x19ABE20", Offset = "0x19ABE20", Length = "0x2C")]
		[Token(Token = "0x60000D1")]
		 get { } //Length: 44
	}

	[Token(Token = "0x1700003B")]
	public double end
	{
		[Address(RVA = "0x19AB640", Offset = "0x19AB640", Length = "0x10")]
		[Token(Token = "0x60000B9")]
		 get { } //Length: 16
	}

	[Obsolete("exposedParameter is deprecated and will be removed in a future release", True)]
	[Token(Token = "0x17000059")]
	public List<String> exposedParameters
	{
		[Address(RVA = "0x19AC244", Offset = "0x19AC244", Length = "0x78")]
		[Token(Token = "0x60000E8")]
		 get { } //Length: 120
	}

	[Token(Token = "0x1700005F")]
	public double extrapolatedDuration
	{
		[Address(RVA = "0x19ACA54", Offset = "0x19ACA54", Length = "0xCC")]
		[Token(Token = "0x60000FE")]
		 get { } //Length: 204
	}

	[Token(Token = "0x1700005E")]
	public double extrapolatedStart
	{
		[Address(RVA = "0x19ACA3C", Offset = "0x19ACA3C", Length = "0x18")]
		[Token(Token = "0x60000FD")]
		 get { } //Length: 24
	}

	[Token(Token = "0x1700004F")]
	public bool hasBlendIn
	{
		[Address(RVA = "0x19ABCFC", Offset = "0x19ABCFC", Length = "0x2C")]
		[Token(Token = "0x60000DB")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000050")]
	public bool hasBlendOut
	{
		[Address(RVA = "0x19ABB1C", Offset = "0x19ABB1C", Length = "0x2C")]
		[Token(Token = "0x60000DC")]
		 get { } //Length: 44
	}

	[Token(Token = "0x17000041")]
	public override bool hasCurves
	{
		[Address(RVA = "0x19AB880", Offset = "0x19AB880", Length = "0x8C")]
		[Token(Token = "0x60000C2")]
		 get { } //Length: 140
	}

	[Token(Token = "0x17000037")]
	public bool hasPostExtrapolation
	{
		[Address(RVA = "0x19AB1A8", Offset = "0x19AB1A8", Length = "0x20")]
		[Token(Token = "0x60000B2")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000036")]
	public bool hasPreExtrapolation
	{
		[Address(RVA = "0x19AB188", Offset = "0x19AB188", Length = "0x20")]
		[Token(Token = "0x60000B1")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000051")]
	public AnimationCurve mixInCurve
	{
		[Address(RVA = "0x19ABFE8", Offset = "0x19ABFE8", Length = "0x8C")]
		[Token(Token = "0x60000DD")]
		 get { } //Length: 140
		[Address(RVA = "0x19AC08C", Offset = "0x19AC08C", Length = "0x8")]
		[Token(Token = "0x60000DE")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000053")]
	public double mixInDuration
	{
		[Address(RVA = "0x19AC0B4", Offset = "0x19AC0B4", Length = "0x44")]
		[Token(Token = "0x60000E0")]
		 get { } //Length: 68
	}

	[Token(Token = "0x17000052")]
	public float mixInPercentage
	{
		[Address(RVA = "0x19AC094", Offset = "0x19AC094", Length = "0x20")]
		[Token(Token = "0x60000DF")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000054")]
	public AnimationCurve mixOutCurve
	{
		[Address(RVA = "0x19AC0F8", Offset = "0x19AC0F8", Length = "0x8C")]
		[Token(Token = "0x60000E1")]
		 get { } //Length: 140
		[Address(RVA = "0x19AC19C", Offset = "0x19AC19C", Length = "0x8")]
		[Token(Token = "0x60000E2")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000056")]
	public double mixOutDuration
	{
		[Address(RVA = "0x19AC1D0", Offset = "0x19AC1D0", Length = "0x44")]
		[Token(Token = "0x60000E4")]
		 get { } //Length: 68
	}

	[Token(Token = "0x17000057")]
	public float mixOutPercentage
	{
		[Address(RVA = "0x19AC214", Offset = "0x19AC214", Length = "0x20")]
		[Token(Token = "0x60000E5")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000055")]
	public double mixOutTime
	{
		[Address(RVA = "0x19AC1A4", Offset = "0x19AC1A4", Length = "0x2C")]
		[Token(Token = "0x60000E3")]
		 get { } //Length: 44
	}

	[Obsolete("parentTrack is deprecated and will be removed in a future release. Use GetParentTrack() and TimelineClipExtensions::MoveToTrack() or TimelineClipExtensions::TryMoveToTrack() instead.", False)]
	[Token(Token = "0x17000046")]
	public TrackAsset parentTrack
	{
		[Address(RVA = "0x19AB938", Offset = "0x19AB938", Length = "0x8")]
		[Token(Token = "0x60000C9")]
		 get { } //Length: 8
		[Address(RVA = "0x19AB940", Offset = "0x19AB940", Length = "0x4")]
		[Token(Token = "0x60000CA")]
		 set { } //Length: 4
	}

	[Token(Token = "0x1700005C")]
	public internal ClipExtrapolation postExtrapolationMode
	{
		[Address(RVA = "0x19AC9A8", Offset = "0x19AC9A8", Length = "0x24")]
		[Token(Token = "0x60000F4")]
		 get { } //Length: 36
		[Address(RVA = "0x19A7A70", Offset = "0x19A7A70", Length = "0x34")]
		[Token(Token = "0x60000F5")]
		internal set { } //Length: 52
	}

	[Token(Token = "0x1700005D")]
	public internal ClipExtrapolation preExtrapolationMode
	{
		[Address(RVA = "0x19AC9CC", Offset = "0x19AC9CC", Length = "0x24")]
		[Token(Token = "0x60000F6")]
		 get { } //Length: 36
		[Address(RVA = "0x19A7A3C", Offset = "0x19A7A3C", Length = "0x34")]
		[Token(Token = "0x60000F7")]
		internal set { } //Length: 52
	}

	[Token(Token = "0x17000058")]
	public internal bool recordable
	{
		[Address(RVA = "0x19AC234", Offset = "0x19AC234", Length = "0x8")]
		[Token(Token = "0x60000E6")]
		 get { } //Length: 8
		[Address(RVA = "0x19AC23C", Offset = "0x19AC23C", Length = "0x8")]
		[Token(Token = "0x60000E7")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000039")]
	public double start
	{
		[Address(RVA = "0x19AB468", Offset = "0x19AB468", Length = "0x8")]
		[Token(Token = "0x60000B5")]
		 get { } //Length: 8
		[Address(RVA = "0x19A7690", Offset = "0x19A7690", Length = "0x140")]
		[Token(Token = "0x60000B6")]
		 set { } //Length: 320
	}

	[Token(Token = "0x17000038")]
	public double timeScale
	{
		[Address(RVA = "0x19AB1C8", Offset = "0x19AB1C8", Length = "0xD8")]
		[Token(Token = "0x60000B3")]
		 get { } //Length: 216
		[Address(RVA = "0x19AB390", Offset = "0x19AB390", Length = "0xD4")]
		[Token(Token = "0x60000B4")]
		 set { } //Length: 212
	}

	[Obsolete("underlyingAsset property is obsolete. Use asset property instead", True)]
	[Token(Token = "0x17000045")]
	public object underlyingAsset
	{
		[Address(RVA = "0x19AB92C", Offset = "0x19AB92C", Length = "0x8")]
		[Token(Token = "0x60000C7")]
		 get { } //Length: 8
		[Address(RVA = "0x19AB934", Offset = "0x19AB934", Length = "0x4")]
		[Token(Token = "0x60000C8")]
		 set { } //Length: 4
	}

	[Token(Token = "0x17000043")]
	private override object UnityEngine.Timeline.ICurvesOwner.assetOwner
	{
		[Address(RVA = "0x19AB91C", Offset = "0x19AB91C", Length = "0x8")]
		[Token(Token = "0x60000C5")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000040")]
	private override string UnityEngine.Timeline.ICurvesOwner.defaultCurvesName
	{
		[Address(RVA = "0x19AB828", Offset = "0x19AB828", Length = "0x58")]
		[Token(Token = "0x60000C1")]
		private get { } //Length: 88
	}

	[Token(Token = "0x17000044")]
	private override TrackAsset UnityEngine.Timeline.ICurvesOwner.targetTrack
	{
		[Address(RVA = "0x19AB924", Offset = "0x19AB924", Length = "0x8")]
		[Token(Token = "0x60000C6")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x19ACF58", Offset = "0x19ACF58", Length = "0x84")]
	[Token(Token = "0x6000107")]
	private static TimelineClip() { }

	[Address(RVA = "0x19AB058", Offset = "0x19AB058", Length = "0x3C")]
	[Token(Token = "0x60000B0")]
	internal TimelineClip(TrackAsset parent) { }

	[Address(RVA = "0x19ACE94", Offset = "0x19ACE94", Length = "0xC4")]
	[Token(Token = "0x6000105")]
	private static double CalculateEasingRatio(double easeIn, double easeOut) { }

	[Address(RVA = "0x19ACE04", Offset = "0x19ACE04", Length = "0x90")]
	[Token(Token = "0x6000104")]
	public void ConformEaseValues() { }

	[Address(RVA = "0x19ACB20", Offset = "0x19ACB20", Length = "0xCC")]
	[Token(Token = "0x6000100")]
	public override void CreateCurves(string curvesClipName) { }

	[Address(RVA = "0x19AC490", Offset = "0x19AC490", Length = "0xD8")]
	[Token(Token = "0x60000EC")]
	public float EvaluateMixIn(double time) { }

	[Address(RVA = "0x19AC398", Offset = "0x19AC398", Length = "0xF8")]
	[Token(Token = "0x60000EB")]
	public float EvaluateMixOut(double time) { }

	[Address(RVA = "0x19AC86C", Offset = "0x19AC86C", Length = "0x44")]
	[Token(Token = "0x60000F1")]
	internal double FromLocalTimeUnbound(double time) { }

	[Address(RVA = "0x19AC8B0", Offset = "0x19AC8B0", Length = "0xF8")]
	[Token(Token = "0x60000F2")]
	public AnimationClip get_animationClip() { }

	[Address(RVA = "0x19AB90C", Offset = "0x19AB90C", Length = "0x8")]
	[Token(Token = "0x60000C3")]
	public override object get_asset() { }

	[Address(RVA = "0x19ABFC8", Offset = "0x19ABFC8", Length = "0x8")]
	[Token(Token = "0x60000D7")]
	public BlendCurveMode get_blendInCurveMode() { }

	[Address(RVA = "0x19ABE78", Offset = "0x19ABE78", Length = "0x20")]
	[Token(Token = "0x60000D3")]
	public double get_blendInDuration() { }

	[Address(RVA = "0x19ABFD8", Offset = "0x19ABFD8", Length = "0x8")]
	[Token(Token = "0x60000D9")]
	public BlendCurveMode get_blendOutCurveMode() { }

	[Address(RVA = "0x19ABF20", Offset = "0x19ABF20", Length = "0x20")]
	[Token(Token = "0x60000D5")]
	public double get_blendOutDuration() { }

	[Address(RVA = "0x19AB758", Offset = "0x19AB758", Length = "0xC0")]
	[Token(Token = "0x60000BE")]
	public double get_clipAssetDuration() { }

	[Address(RVA = "0x19AB2A0", Offset = "0x19AB2A0", Length = "0xE4")]
	[Token(Token = "0x60000E9")]
	public ClipCaps get_clipCaps() { }

	[Address(RVA = "0x19AB650", Offset = "0x19AB650", Length = "0x20")]
	[Token(Token = "0x60000BA")]
	public double get_clipIn() { }

	[Address(RVA = "0x19AB818", Offset = "0x19AB818", Length = "0x8")]
	[Token(Token = "0x60000BF")]
	public override AnimationClip get_curves() { }

	[Address(RVA = "0x19AB748", Offset = "0x19AB748", Length = "0x8")]
	[Token(Token = "0x60000BC")]
	public string get_displayName() { }

	[Address(RVA = "0x19AB638", Offset = "0x19AB638", Length = "0x8")]
	[Token(Token = "0x60000B7")]
	public override double get_duration() { }

	[Address(RVA = "0x19ABA60", Offset = "0x19ABA60", Length = "0xBC")]
	[Token(Token = "0x60000CD")]
	public double get_easeInDuration() { }

	[Address(RVA = "0x19ABC40", Offset = "0x19ABC40", Length = "0xBC")]
	[Token(Token = "0x60000CF")]
	public double get_easeOutDuration() { }

	[Address(RVA = "0x19ABE4C", Offset = "0x19ABE4C", Length = "0x2C")]
	[Token(Token = "0x60000D2")]
	public double get_easeOutTime() { }

	[Address(RVA = "0x19ABE20", Offset = "0x19ABE20", Length = "0x2C")]
	[Token(Token = "0x60000D1")]
	public double get_eastOutTime() { }

	[Address(RVA = "0x19AB640", Offset = "0x19AB640", Length = "0x10")]
	[Token(Token = "0x60000B9")]
	public double get_end() { }

	[Address(RVA = "0x19AC244", Offset = "0x19AC244", Length = "0x78")]
	[Token(Token = "0x60000E8")]
	public List<String> get_exposedParameters() { }

	[Address(RVA = "0x19ACA54", Offset = "0x19ACA54", Length = "0xCC")]
	[Token(Token = "0x60000FE")]
	public double get_extrapolatedDuration() { }

	[Address(RVA = "0x19ACA3C", Offset = "0x19ACA3C", Length = "0x18")]
	[Token(Token = "0x60000FD")]
	public double get_extrapolatedStart() { }

	[Address(RVA = "0x19ABCFC", Offset = "0x19ABCFC", Length = "0x2C")]
	[Token(Token = "0x60000DB")]
	public bool get_hasBlendIn() { }

	[Address(RVA = "0x19ABB1C", Offset = "0x19ABB1C", Length = "0x2C")]
	[Token(Token = "0x60000DC")]
	public bool get_hasBlendOut() { }

	[Address(RVA = "0x19AB880", Offset = "0x19AB880", Length = "0x8C")]
	[Token(Token = "0x60000C2")]
	public override bool get_hasCurves() { }

	[Address(RVA = "0x19AB1A8", Offset = "0x19AB1A8", Length = "0x20")]
	[Token(Token = "0x60000B2")]
	public bool get_hasPostExtrapolation() { }

	[Address(RVA = "0x19AB188", Offset = "0x19AB188", Length = "0x20")]
	[Token(Token = "0x60000B1")]
	public bool get_hasPreExtrapolation() { }

	[Address(RVA = "0x19ABFE8", Offset = "0x19ABFE8", Length = "0x8C")]
	[Token(Token = "0x60000DD")]
	public AnimationCurve get_mixInCurve() { }

	[Address(RVA = "0x19AC0B4", Offset = "0x19AC0B4", Length = "0x44")]
	[Token(Token = "0x60000E0")]
	public double get_mixInDuration() { }

	[Address(RVA = "0x19AC094", Offset = "0x19AC094", Length = "0x20")]
	[Token(Token = "0x60000DF")]
	public float get_mixInPercentage() { }

	[Address(RVA = "0x19AC0F8", Offset = "0x19AC0F8", Length = "0x8C")]
	[Token(Token = "0x60000E1")]
	public AnimationCurve get_mixOutCurve() { }

	[Address(RVA = "0x19AC1D0", Offset = "0x19AC1D0", Length = "0x44")]
	[Token(Token = "0x60000E4")]
	public double get_mixOutDuration() { }

	[Address(RVA = "0x19AC214", Offset = "0x19AC214", Length = "0x20")]
	[Token(Token = "0x60000E5")]
	public float get_mixOutPercentage() { }

	[Address(RVA = "0x19AC1A4", Offset = "0x19AC1A4", Length = "0x2C")]
	[Token(Token = "0x60000E3")]
	public double get_mixOutTime() { }

	[Address(RVA = "0x19AB938", Offset = "0x19AB938", Length = "0x8")]
	[Token(Token = "0x60000C9")]
	public TrackAsset get_parentTrack() { }

	[Address(RVA = "0x19AC9A8", Offset = "0x19AC9A8", Length = "0x24")]
	[Token(Token = "0x60000F4")]
	public ClipExtrapolation get_postExtrapolationMode() { }

	[Address(RVA = "0x19AC9CC", Offset = "0x19AC9CC", Length = "0x24")]
	[Token(Token = "0x60000F6")]
	public ClipExtrapolation get_preExtrapolationMode() { }

	[Address(RVA = "0x19AC234", Offset = "0x19AC234", Length = "0x8")]
	[Token(Token = "0x60000E6")]
	public bool get_recordable() { }

	[Address(RVA = "0x19AB468", Offset = "0x19AB468", Length = "0x8")]
	[Token(Token = "0x60000B5")]
	public double get_start() { }

	[Address(RVA = "0x19AB1C8", Offset = "0x19AB1C8", Length = "0xD8")]
	[Token(Token = "0x60000B3")]
	public double get_timeScale() { }

	[Address(RVA = "0x19AB92C", Offset = "0x19AB92C", Length = "0x8")]
	[Token(Token = "0x60000C7")]
	public object get_underlyingAsset() { }

	[Address(RVA = "0x19AC074", Offset = "0x19AC074", Length = "0x18")]
	[Token(Token = "0x60000ED")]
	private static AnimationCurve GetDefaultMixInCurve() { }

	[Address(RVA = "0x19AC184", Offset = "0x19AC184", Length = "0x18")]
	[Token(Token = "0x60000EE")]
	private static AnimationCurve GetDefaultMixOutCurve() { }

	[Address(RVA = "0x19AC6A8", Offset = "0x19AC6A8", Length = "0x11C")]
	[Token(Token = "0x60000FF")]
	private static double GetExtrapolatedTime(double time, ClipExtrapolation mode, double duration) { }

	[Address(RVA = "0x19AB944", Offset = "0x19AB944", Length = "0x8")]
	[Token(Token = "0x60000CB")]
	public TrackAsset GetParentTrack() { }

	[Address(RVA = "0x19AC2BC", Offset = "0x19AC2BC", Length = "0xDC")]
	[Token(Token = "0x60000EA")]
	internal int Hash() { }

	[Address(RVA = "0x19ACA00", Offset = "0x19ACA00", Length = "0x3C")]
	[Token(Token = "0x60000FA")]
	public bool IsExtrapolatedTime(double sequenceTime) { }

	[Address(RVA = "0x19AC7C4", Offset = "0x19AC7C4", Length = "0x58")]
	[Token(Token = "0x60000FC")]
	public bool IsPostExtrapolatedTime(double sequenceTime) { }

	[Address(RVA = "0x19AC658", Offset = "0x19AC658", Length = "0x50")]
	[Token(Token = "0x60000FB")]
	public bool IsPreExtrapolatedTime(double sequenceTime) { }

	[Address(RVA = "0x19AB470", Offset = "0x19AB470", Length = "0x11C")]
	[Token(Token = "0x60000F3")]
	private static double SanitizeTimeValue(double value, double defaultValue) { }

	[Address(RVA = "0x19AB914", Offset = "0x19AB914", Length = "0x8")]
	[Token(Token = "0x60000C4")]
	public void set_asset(object value) { }

	[Address(RVA = "0x19ABFD0", Offset = "0x19ABFD0", Length = "0x8")]
	[Token(Token = "0x60000D8")]
	public void set_blendInCurveMode(BlendCurveMode value) { }

	[Address(RVA = "0x19ABE98", Offset = "0x19ABE98", Length = "0x88")]
	[Token(Token = "0x60000D4")]
	public void set_blendInDuration(double value) { }

	[Address(RVA = "0x19ABFE0", Offset = "0x19ABFE0", Length = "0x8")]
	[Token(Token = "0x60000DA")]
	public void set_blendOutCurveMode(BlendCurveMode value) { }

	[Address(RVA = "0x19ABF40", Offset = "0x19ABF40", Length = "0x88")]
	[Token(Token = "0x60000D6")]
	public void set_blendOutDuration(double value) { }

	[Address(RVA = "0x19AB670", Offset = "0x19AB670", Length = "0xD8")]
	[Token(Token = "0x60000BB")]
	public void set_clipIn(double value) { }

	[Address(RVA = "0x19AB820", Offset = "0x19AB820", Length = "0x8")]
	[Token(Token = "0x60000C0")]
	internal void set_curves(AnimationClip value) { }

	[Address(RVA = "0x19AB750", Offset = "0x19AB750", Length = "0x8")]
	[Token(Token = "0x60000BD")]
	public void set_displayName(string value) { }

	[Address(RVA = "0x19A77D0", Offset = "0x19A77D0", Length = "0x118")]
	[Token(Token = "0x60000B8")]
	public void set_duration(double value) { }

	[Address(RVA = "0x19ABB48", Offset = "0x19ABB48", Length = "0xF8")]
	[Token(Token = "0x60000CE")]
	public void set_easeInDuration(double value) { }

	[Address(RVA = "0x19ABD28", Offset = "0x19ABD28", Length = "0xF8")]
	[Token(Token = "0x60000D0")]
	public void set_easeOutDuration(double value) { }

	[Address(RVA = "0x19AC08C", Offset = "0x19AC08C", Length = "0x8")]
	[Token(Token = "0x60000DE")]
	public void set_mixInCurve(AnimationCurve value) { }

	[Address(RVA = "0x19AC19C", Offset = "0x19AC19C", Length = "0x8")]
	[Token(Token = "0x60000E2")]
	public void set_mixOutCurve(AnimationCurve value) { }

	[Address(RVA = "0x19AB940", Offset = "0x19AB940", Length = "0x4")]
	[Token(Token = "0x60000CA")]
	public void set_parentTrack(TrackAsset value) { }

	[Address(RVA = "0x19A7A70", Offset = "0x19A7A70", Length = "0x34")]
	[Token(Token = "0x60000F5")]
	internal void set_postExtrapolationMode(ClipExtrapolation value) { }

	[Address(RVA = "0x19A7A3C", Offset = "0x19A7A3C", Length = "0x34")]
	[Token(Token = "0x60000F7")]
	internal void set_preExtrapolationMode(ClipExtrapolation value) { }

	[Address(RVA = "0x19AC23C", Offset = "0x19AC23C", Length = "0x8")]
	[Token(Token = "0x60000E7")]
	internal void set_recordable(bool value) { }

	[Address(RVA = "0x19A7690", Offset = "0x19A7690", Length = "0x140")]
	[Token(Token = "0x60000B6")]
	public void set_start(double value) { }

	[Address(RVA = "0x19AB390", Offset = "0x19AB390", Length = "0xD4")]
	[Token(Token = "0x60000B4")]
	public void set_timeScale(double value) { }

	[Address(RVA = "0x19AB934", Offset = "0x19AB934", Length = "0x4")]
	[Token(Token = "0x60000C8")]
	public void set_underlyingAsset(object value) { }

	[Address(RVA = "0x19AB094", Offset = "0x19AB094", Length = "0xF4")]
	[Token(Token = "0x60000CC")]
	internal void SetParentTrack_Internal(TrackAsset newParentTrack) { }

	[Address(RVA = "0x19AC9F0", Offset = "0x19AC9F0", Length = "0x8")]
	[Token(Token = "0x60000F8")]
	internal void SetPostExtrapolationTime(double time) { }

	[Address(RVA = "0x19AC9F8", Offset = "0x19AC9F8", Length = "0x8")]
	[Token(Token = "0x60000F9")]
	internal void SetPreExtrapolationTime(double time) { }

	[Address(RVA = "0x19AC568", Offset = "0x19AC568", Length = "0xF0")]
	[Token(Token = "0x60000EF")]
	public double ToLocalTime(double time) { }

	[Address(RVA = "0x19AC81C", Offset = "0x19AC81C", Length = "0x50")]
	[Token(Token = "0x60000F0")]
	public double ToLocalTimeUnbound(double time) { }

	[Address(RVA = "0x19ACC34", Offset = "0x19ACC34", Length = "0x1D0")]
	[Token(Token = "0x6000103")]
	public virtual string ToString() { }

	[Address(RVA = "0x19ACBF8", Offset = "0x19ACBF8", Length = "0x3C")]
	[Token(Token = "0x6000102")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	[Address(RVA = "0x19ACBEC", Offset = "0x19ACBEC", Length = "0xC")]
	[Token(Token = "0x6000101")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	[Address(RVA = "0x19AB91C", Offset = "0x19AB91C", Length = "0x8")]
	[Token(Token = "0x60000C5")]
	private override object UnityEngine.Timeline.ICurvesOwner.get_assetOwner() { }

	[Address(RVA = "0x19AB828", Offset = "0x19AB828", Length = "0x58")]
	[Token(Token = "0x60000C1")]
	private override string UnityEngine.Timeline.ICurvesOwner.get_defaultCurvesName() { }

	[Address(RVA = "0x19AB924", Offset = "0x19AB924", Length = "0x8")]
	[Token(Token = "0x60000C6")]
	private override TrackAsset UnityEngine.Timeline.ICurvesOwner.get_targetTrack() { }

	[Address(RVA = "0x19AB464", Offset = "0x19AB464", Length = "0x4")]
	[Token(Token = "0x6000106")]
	private void UpdateDirty(double oldValue, double newValue) { }

	[Address(RVA = "0x19AAFE4", Offset = "0x19AAFE4", Length = "0x3C")]
	[Token(Token = "0x60000AF")]
	private void UpgradeToLatestVersion() { }

}

