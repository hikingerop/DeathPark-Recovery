namespace UnityEngine.EventSystems;

[Token(Token = "0x2000099")]
public class PointerEventData : BaseEventData
{
	[Token(Token = "0x200009B")]
	internal enum FramePressState
	{
		Pressed = 0,
		Released = 1,
		PressedAndReleased = 2,
		NotChanged = 3,
	}

	[Token(Token = "0x200009A")]
	internal enum InputButton
	{
		Left = 0,
		Right = 1,
		Middle = 2,
	}

	[CompilerGenerated]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40002AF")]
	private GameObject <pointerEnter>k__BackingField; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002B0")]
	private GameObject m_PointerPress; //Field offset: 0x28
	[CompilerGenerated]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002B1")]
	private GameObject <lastPress>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002B2")]
	private GameObject <rawPointerPress>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40002B3")]
	private GameObject <pointerDrag>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40002B4")]
	private GameObject <pointerClick>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40002B5")]
	private RaycastResult <pointerCurrentRaycast>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40002B6")]
	private RaycastResult <pointerPressRaycast>k__BackingField; //Field offset: 0xA0
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x40002B7")]
	public List<GameObject> hovered; //Field offset: 0xF0
	[CompilerGenerated]
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x40002B8")]
	private bool <eligibleForClick>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xFC")]
	[Token(Token = "0x40002B9")]
	private int <displayIndex>k__BackingField; //Field offset: 0xFC
	[CompilerGenerated]
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40002BA")]
	private int <pointerId>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	[FieldOffset(Offset = "0x104")]
	[Token(Token = "0x40002BB")]
	private Vector2 <position>k__BackingField; //Field offset: 0x104
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10C")]
	[Token(Token = "0x40002BC")]
	private Vector2 <delta>k__BackingField; //Field offset: 0x10C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x114")]
	[Token(Token = "0x40002BD")]
	private Vector2 <pressPosition>k__BackingField; //Field offset: 0x114
	[CompilerGenerated]
	[FieldOffset(Offset = "0x11C")]
	[Token(Token = "0x40002BE")]
	private Vector3 <worldPosition>k__BackingField; //Field offset: 0x11C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x128")]
	[Token(Token = "0x40002BF")]
	private Vector3 <worldNormal>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	[FieldOffset(Offset = "0x134")]
	[Token(Token = "0x40002C0")]
	private float <clickTime>k__BackingField; //Field offset: 0x134
	[CompilerGenerated]
	[FieldOffset(Offset = "0x138")]
	[Token(Token = "0x40002C1")]
	private int <clickCount>k__BackingField; //Field offset: 0x138
	[CompilerGenerated]
	[FieldOffset(Offset = "0x13C")]
	[Token(Token = "0x40002C2")]
	private Vector2 <scrollDelta>k__BackingField; //Field offset: 0x13C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x144")]
	[Token(Token = "0x40002C3")]
	private bool <useDragThreshold>k__BackingField; //Field offset: 0x144
	[CompilerGenerated]
	[FieldOffset(Offset = "0x145")]
	[Token(Token = "0x40002C4")]
	private bool <dragging>k__BackingField; //Field offset: 0x145
	[CompilerGenerated]
	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x40002C5")]
	private InputButton <button>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14C")]
	[Token(Token = "0x40002C6")]
	private float <pressure>k__BackingField; //Field offset: 0x14C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x40002C7")]
	private float <tangentialPressure>k__BackingField; //Field offset: 0x150
	[CompilerGenerated]
	[FieldOffset(Offset = "0x154")]
	[Token(Token = "0x40002C8")]
	private float <altitudeAngle>k__BackingField; //Field offset: 0x154
	[CompilerGenerated]
	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x40002C9")]
	private float <azimuthAngle>k__BackingField; //Field offset: 0x158
	[CompilerGenerated]
	[FieldOffset(Offset = "0x15C")]
	[Token(Token = "0x40002CA")]
	private float <twist>k__BackingField; //Field offset: 0x15C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x40002CB")]
	private Vector2 <tilt>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	[FieldOffset(Offset = "0x168")]
	[Token(Token = "0x40002CC")]
	private PenStatus <penStatus>k__BackingField; //Field offset: 0x168
	[CompilerGenerated]
	[FieldOffset(Offset = "0x16C")]
	[Token(Token = "0x40002CD")]
	private Vector2 <radius>k__BackingField; //Field offset: 0x16C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x174")]
	[Token(Token = "0x40002CE")]
	private Vector2 <radiusVariance>k__BackingField; //Field offset: 0x174
	[CompilerGenerated]
	[FieldOffset(Offset = "0x17C")]
	[Token(Token = "0x40002CF")]
	private bool <fullyExited>k__BackingField; //Field offset: 0x17C
	[CompilerGenerated]
	[FieldOffset(Offset = "0x17D")]
	[Token(Token = "0x40002D0")]
	private bool <reentered>k__BackingField; //Field offset: 0x17D

	[Token(Token = "0x170001A8")]
	public float altitudeAngle
	{
		[Address(RVA = "0x1D03228", Offset = "0x1D03228", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000628")]
		 get { } //Length: 8
		[Address(RVA = "0x1D03230", Offset = "0x1D03230", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000629")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001A9")]
	public float azimuthAngle
	{
		[Address(RVA = "0x1D03238", Offset = "0x1D03238", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600062A")]
		 get { } //Length: 8
		[Address(RVA = "0x1D03240", Offset = "0x1D03240", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600062B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001A5")]
	public InputButton button
	{
		[Address(RVA = "0x1D031F8", Offset = "0x1D031F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000622")]
		 get { } //Length: 8
		[Address(RVA = "0x1D03200", Offset = "0x1D03200", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000623")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001A1")]
	public int clickCount
	{
		[Address(RVA = "0x1D031B0", Offset = "0x1D031B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600061A")]
		 get { } //Length: 8
		[Address(RVA = "0x1D031B8", Offset = "0x1D031B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600061B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001A0")]
	public float clickTime
	{
		[Address(RVA = "0x1D031A0", Offset = "0x1D031A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000618")]
		 get { } //Length: 8
		[Address(RVA = "0x1D031A8", Offset = "0x1D031A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000619")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700019C")]
	public Vector2 delta
	{
		[Address(RVA = "0x1D03130", Offset = "0x1D03130", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000610")]
		 get { } //Length: 12
		[Address(RVA = "0x1D0313C", Offset = "0x1D0313C", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000611")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000199")]
	public int displayIndex
	{
		[Address(RVA = "0x1D030F8", Offset = "0x1D030F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600060A")]
		 get { } //Length: 8
		[Address(RVA = "0x1D03100", Offset = "0x1D03100", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600060B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001A4")]
	public bool dragging
	{
		[Address(RVA = "0x1D031E8", Offset = "0x1D031E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000620")]
		 get { } //Length: 8
		[Address(RVA = "0x1D031F0", Offset = "0x1D031F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000621")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000198")]
	public bool eligibleForClick
	{
		[Address(RVA = "0x1D030E8", Offset = "0x1D030E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000608")]
		 get { } //Length: 8
		[Address(RVA = "0x1D030F0", Offset = "0x1D030F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000609")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001B1")]
	public Camera enterEventCamera
	{
		[Address(RVA = "0x1D0343C", Offset = "0x1D0343C", Length = "0x90")]
		[Token(Token = "0x600063D")]
		 get { } //Length: 144
	}

	[Token(Token = "0x170001AF")]
	public bool fullyExited
	{
		[Address(RVA = "0x1D032B0", Offset = "0x1D032B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000636")]
		 get { } //Length: 8
		[Address(RVA = "0x1D032B8", Offset = "0x1D032B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000637")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000192")]
	public private GameObject lastPress
	{
		[Address(RVA = "0x1D03070", Offset = "0x1D03070", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005FC")]
		 get { } //Length: 8
		[Address(RVA = "0x1D03078", Offset = "0x1D03078", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005FD")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170001AC")]
	public PenStatus penStatus
	{
		[Address(RVA = "0x1D03270", Offset = "0x1D03270", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000630")]
		 get { } //Length: 8
		[Address(RVA = "0x1D03278", Offset = "0x1D03278", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000631")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000195")]
	public GameObject pointerClick
	{
		[Address(RVA = "0x1D030A0", Offset = "0x1D030A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000602")]
		 get { } //Length: 8
		[Address(RVA = "0x1D030A8", Offset = "0x1D030A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000603")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000196")]
	public RaycastResult pointerCurrentRaycast
	{
		[Address(RVA = "0x1D030B0", Offset = "0x1D030B0", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x6000604")]
		 get { } //Length: 16
		[Address(RVA = "0x1D030C0", Offset = "0x1D030C0", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000605")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000194")]
	public GameObject pointerDrag
	{
		[Address(RVA = "0x1D03090", Offset = "0x1D03090", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000600")]
		 get { } //Length: 8
		[Address(RVA = "0x1D03098", Offset = "0x1D03098", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000601")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000191")]
	public GameObject pointerEnter
	{
		[Address(RVA = "0x1D03060", Offset = "0x1D03060", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005FA")]
		 get { } //Length: 8
		[Address(RVA = "0x1D03068", Offset = "0x1D03068", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005FB")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700019A")]
	public int pointerId
	{
		[Address(RVA = "0x1D03108", Offset = "0x1D03108", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600060C")]
		 get { } //Length: 8
		[Address(RVA = "0x1D03110", Offset = "0x1D03110", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600060D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001B3")]
	public GameObject pointerPress
	{
		[Address(RVA = "0x1D0355C", Offset = "0x1D0355C", Length = "0x8")]
		[Token(Token = "0x600063F")]
		 get { } //Length: 8
		[Address(RVA = "0x1D03564", Offset = "0x1D03564", Length = "0x7C")]
		[Token(Token = "0x6000640")]
		 set { } //Length: 124
	}

	[Token(Token = "0x17000197")]
	public RaycastResult pointerPressRaycast
	{
		[Address(RVA = "0x1D030CC", Offset = "0x1D030CC", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x6000606")]
		 get { } //Length: 16
		[Address(RVA = "0x1D030DC", Offset = "0x1D030DC", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000607")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700019B")]
	public Vector2 position
	{
		[Address(RVA = "0x1D03118", Offset = "0x1D03118", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x600060E")]
		 get { } //Length: 12
		[Address(RVA = "0x1D03124", Offset = "0x1D03124", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x600060F")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170001B2")]
	public Camera pressEventCamera
	{
		[Address(RVA = "0x1D034CC", Offset = "0x1D034CC", Length = "0x90")]
		[Token(Token = "0x600063E")]
		 get { } //Length: 144
	}

	[Token(Token = "0x1700019D")]
	public Vector2 pressPosition
	{
		[Address(RVA = "0x1D03148", Offset = "0x1D03148", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000612")]
		 get { } //Length: 12
		[Address(RVA = "0x1D03154", Offset = "0x1D03154", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000613")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170001A6")]
	public float pressure
	{
		[Address(RVA = "0x1D03208", Offset = "0x1D03208", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000624")]
		 get { } //Length: 8
		[Address(RVA = "0x1D03210", Offset = "0x1D03210", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000625")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001AD")]
	public Vector2 radius
	{
		[Address(RVA = "0x1D03280", Offset = "0x1D03280", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000632")]
		 get { } //Length: 12
		[Address(RVA = "0x1D0328C", Offset = "0x1D0328C", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000633")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170001AE")]
	public Vector2 radiusVariance
	{
		[Address(RVA = "0x1D03298", Offset = "0x1D03298", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000634")]
		 get { } //Length: 12
		[Address(RVA = "0x1D032A4", Offset = "0x1D032A4", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000635")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000193")]
	public GameObject rawPointerPress
	{
		[Address(RVA = "0x1D03080", Offset = "0x1D03080", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005FE")]
		 get { } //Length: 8
		[Address(RVA = "0x1D03088", Offset = "0x1D03088", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60005FF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001B0")]
	public bool reentered
	{
		[Address(RVA = "0x1D032C0", Offset = "0x1D032C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000638")]
		 get { } //Length: 8
		[Address(RVA = "0x1D032C8", Offset = "0x1D032C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000639")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001A2")]
	public Vector2 scrollDelta
	{
		[Address(RVA = "0x1D031C0", Offset = "0x1D031C0", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x600061C")]
		 get { } //Length: 12
		[Address(RVA = "0x1D031CC", Offset = "0x1D031CC", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x600061D")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170001A7")]
	public float tangentialPressure
	{
		[Address(RVA = "0x1D03218", Offset = "0x1D03218", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000626")]
		 get { } //Length: 8
		[Address(RVA = "0x1D03220", Offset = "0x1D03220", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000627")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001AB")]
	public Vector2 tilt
	{
		[Address(RVA = "0x1D03258", Offset = "0x1D03258", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x600062E")]
		 get { } //Length: 12
		[Address(RVA = "0x1D03264", Offset = "0x1D03264", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x600062F")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170001AA")]
	public float twist
	{
		[Address(RVA = "0x1D03248", Offset = "0x1D03248", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600062C")]
		 get { } //Length: 8
		[Address(RVA = "0x1D03250", Offset = "0x1D03250", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600062D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001A3")]
	public bool useDragThreshold
	{
		[Address(RVA = "0x1D031D8", Offset = "0x1D031D8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600061E")]
		 get { } //Length: 8
		[Address(RVA = "0x1D031E0", Offset = "0x1D031E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600061F")]
		 set { } //Length: 8
	}

	[Obsolete("Use either pointerCurrentRaycast.worldNormal or pointerPressRaycast.worldNormal")]
	[Token(Token = "0x1700019F")]
	public Vector3 worldNormal
	{
		[Address(RVA = "0x1D03180", Offset = "0x1D03180", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x6000616")]
		 get { } //Length: 16
		[Address(RVA = "0x1D03190", Offset = "0x1D03190", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x6000617")]
		 set { } //Length: 16
	}

	[Obsolete("Use either pointerCurrentRaycast.worldPosition or pointerPressRaycast.worldPosition")]
	[Token(Token = "0x1700019E")]
	public Vector3 worldPosition
	{
		[Address(RVA = "0x1D03160", Offset = "0x1D03160", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x6000614")]
		 get { } //Length: 16
		[Address(RVA = "0x1D03170", Offset = "0x1D03170", Length = "0x10")]
		[CompilerGenerated]
		[Token(Token = "0x6000615")]
		 set { } //Length: 16
	}

	[Address(RVA = "0x1D032D0", Offset = "0x1D032D0", Length = "0x12C")]
	[Token(Token = "0x600063A")]
	public PointerEventData(EventSystem eventSystem) { }

	[Address(RVA = "0x1D03228", Offset = "0x1D03228", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000628")]
	public float get_altitudeAngle() { }

	[Address(RVA = "0x1D03238", Offset = "0x1D03238", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600062A")]
	public float get_azimuthAngle() { }

	[Address(RVA = "0x1D031F8", Offset = "0x1D031F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000622")]
	public InputButton get_button() { }

	[Address(RVA = "0x1D031B0", Offset = "0x1D031B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600061A")]
	public int get_clickCount() { }

	[Address(RVA = "0x1D031A0", Offset = "0x1D031A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000618")]
	public float get_clickTime() { }

	[Address(RVA = "0x1D03130", Offset = "0x1D03130", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000610")]
	public Vector2 get_delta() { }

	[Address(RVA = "0x1D030F8", Offset = "0x1D030F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600060A")]
	public int get_displayIndex() { }

	[Address(RVA = "0x1D031E8", Offset = "0x1D031E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000620")]
	public bool get_dragging() { }

	[Address(RVA = "0x1D030E8", Offset = "0x1D030E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000608")]
	public bool get_eligibleForClick() { }

	[Address(RVA = "0x1D0343C", Offset = "0x1D0343C", Length = "0x90")]
	[Token(Token = "0x600063D")]
	public Camera get_enterEventCamera() { }

	[Address(RVA = "0x1D032B0", Offset = "0x1D032B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000636")]
	public bool get_fullyExited() { }

	[Address(RVA = "0x1D03070", Offset = "0x1D03070", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005FC")]
	public GameObject get_lastPress() { }

	[Address(RVA = "0x1D03270", Offset = "0x1D03270", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000630")]
	public PenStatus get_penStatus() { }

	[Address(RVA = "0x1D030A0", Offset = "0x1D030A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000602")]
	public GameObject get_pointerClick() { }

	[Address(RVA = "0x1D030B0", Offset = "0x1D030B0", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x6000604")]
	public RaycastResult get_pointerCurrentRaycast() { }

	[Address(RVA = "0x1D03090", Offset = "0x1D03090", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000600")]
	public GameObject get_pointerDrag() { }

	[Address(RVA = "0x1D03060", Offset = "0x1D03060", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005FA")]
	public GameObject get_pointerEnter() { }

	[Address(RVA = "0x1D03108", Offset = "0x1D03108", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600060C")]
	public int get_pointerId() { }

	[Address(RVA = "0x1D0355C", Offset = "0x1D0355C", Length = "0x8")]
	[Token(Token = "0x600063F")]
	public GameObject get_pointerPress() { }

	[Address(RVA = "0x1D030CC", Offset = "0x1D030CC", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x6000606")]
	public RaycastResult get_pointerPressRaycast() { }

	[Address(RVA = "0x1D03118", Offset = "0x1D03118", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x600060E")]
	public Vector2 get_position() { }

	[Address(RVA = "0x1D034CC", Offset = "0x1D034CC", Length = "0x90")]
	[Token(Token = "0x600063E")]
	public Camera get_pressEventCamera() { }

	[Address(RVA = "0x1D03148", Offset = "0x1D03148", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000612")]
	public Vector2 get_pressPosition() { }

	[Address(RVA = "0x1D03208", Offset = "0x1D03208", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000624")]
	public float get_pressure() { }

	[Address(RVA = "0x1D03280", Offset = "0x1D03280", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000632")]
	public Vector2 get_radius() { }

	[Address(RVA = "0x1D03298", Offset = "0x1D03298", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000634")]
	public Vector2 get_radiusVariance() { }

	[Address(RVA = "0x1D03080", Offset = "0x1D03080", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005FE")]
	public GameObject get_rawPointerPress() { }

	[Address(RVA = "0x1D032C0", Offset = "0x1D032C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000638")]
	public bool get_reentered() { }

	[Address(RVA = "0x1D031C0", Offset = "0x1D031C0", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x600061C")]
	public Vector2 get_scrollDelta() { }

	[Address(RVA = "0x1D03218", Offset = "0x1D03218", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000626")]
	public float get_tangentialPressure() { }

	[Address(RVA = "0x1D03258", Offset = "0x1D03258", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x600062E")]
	public Vector2 get_tilt() { }

	[Address(RVA = "0x1D03248", Offset = "0x1D03248", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600062C")]
	public float get_twist() { }

	[Address(RVA = "0x1D031D8", Offset = "0x1D031D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600061E")]
	public bool get_useDragThreshold() { }

	[Address(RVA = "0x1D03180", Offset = "0x1D03180", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x6000616")]
	public Vector3 get_worldNormal() { }

	[Address(RVA = "0x1D03160", Offset = "0x1D03160", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x6000614")]
	public Vector3 get_worldPosition() { }

	[Address(RVA = "0x1D033FC", Offset = "0x1D033FC", Length = "0x20")]
	[Token(Token = "0x600063B")]
	public bool IsPointerMoving() { }

	[Address(RVA = "0x1D0341C", Offset = "0x1D0341C", Length = "0x20")]
	[Token(Token = "0x600063C")]
	public bool IsScrolling() { }

	[Address(RVA = "0x1D03230", Offset = "0x1D03230", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000629")]
	public void set_altitudeAngle(float value) { }

	[Address(RVA = "0x1D03240", Offset = "0x1D03240", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600062B")]
	public void set_azimuthAngle(float value) { }

	[Address(RVA = "0x1D03200", Offset = "0x1D03200", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000623")]
	public void set_button(InputButton value) { }

	[Address(RVA = "0x1D031B8", Offset = "0x1D031B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600061B")]
	public void set_clickCount(int value) { }

	[Address(RVA = "0x1D031A8", Offset = "0x1D031A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000619")]
	public void set_clickTime(float value) { }

	[Address(RVA = "0x1D0313C", Offset = "0x1D0313C", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000611")]
	public void set_delta(Vector2 value) { }

	[Address(RVA = "0x1D03100", Offset = "0x1D03100", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600060B")]
	public void set_displayIndex(int value) { }

	[Address(RVA = "0x1D031F0", Offset = "0x1D031F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000621")]
	public void set_dragging(bool value) { }

	[Address(RVA = "0x1D030F0", Offset = "0x1D030F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000609")]
	public void set_eligibleForClick(bool value) { }

	[Address(RVA = "0x1D032B8", Offset = "0x1D032B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000637")]
	public void set_fullyExited(bool value) { }

	[Address(RVA = "0x1D03078", Offset = "0x1D03078", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005FD")]
	private void set_lastPress(GameObject value) { }

	[Address(RVA = "0x1D03278", Offset = "0x1D03278", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000631")]
	public void set_penStatus(PenStatus value) { }

	[Address(RVA = "0x1D030A8", Offset = "0x1D030A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000603")]
	public void set_pointerClick(GameObject value) { }

	[Address(RVA = "0x1D030C0", Offset = "0x1D030C0", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000605")]
	public void set_pointerCurrentRaycast(RaycastResult value) { }

	[Address(RVA = "0x1D03098", Offset = "0x1D03098", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000601")]
	public void set_pointerDrag(GameObject value) { }

	[Address(RVA = "0x1D03068", Offset = "0x1D03068", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005FB")]
	public void set_pointerEnter(GameObject value) { }

	[Address(RVA = "0x1D03110", Offset = "0x1D03110", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600060D")]
	public void set_pointerId(int value) { }

	[Address(RVA = "0x1D03564", Offset = "0x1D03564", Length = "0x7C")]
	[Token(Token = "0x6000640")]
	public void set_pointerPress(GameObject value) { }

	[Address(RVA = "0x1D030DC", Offset = "0x1D030DC", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000607")]
	public void set_pointerPressRaycast(RaycastResult value) { }

	[Address(RVA = "0x1D03124", Offset = "0x1D03124", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x600060F")]
	public void set_position(Vector2 value) { }

	[Address(RVA = "0x1D03154", Offset = "0x1D03154", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000613")]
	public void set_pressPosition(Vector2 value) { }

	[Address(RVA = "0x1D03210", Offset = "0x1D03210", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000625")]
	public void set_pressure(float value) { }

	[Address(RVA = "0x1D0328C", Offset = "0x1D0328C", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000633")]
	public void set_radius(Vector2 value) { }

	[Address(RVA = "0x1D032A4", Offset = "0x1D032A4", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000635")]
	public void set_radiusVariance(Vector2 value) { }

	[Address(RVA = "0x1D03088", Offset = "0x1D03088", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60005FF")]
	public void set_rawPointerPress(GameObject value) { }

	[Address(RVA = "0x1D032C8", Offset = "0x1D032C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000639")]
	public void set_reentered(bool value) { }

	[Address(RVA = "0x1D031CC", Offset = "0x1D031CC", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x600061D")]
	public void set_scrollDelta(Vector2 value) { }

	[Address(RVA = "0x1D03220", Offset = "0x1D03220", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000627")]
	public void set_tangentialPressure(float value) { }

	[Address(RVA = "0x1D03264", Offset = "0x1D03264", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x600062F")]
	public void set_tilt(Vector2 value) { }

	[Address(RVA = "0x1D03250", Offset = "0x1D03250", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600062D")]
	public void set_twist(float value) { }

	[Address(RVA = "0x1D031E0", Offset = "0x1D031E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600061F")]
	public void set_useDragThreshold(bool value) { }

	[Address(RVA = "0x1D03190", Offset = "0x1D03190", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x6000617")]
	public void set_worldNormal(Vector3 value) { }

	[Address(RVA = "0x1D03170", Offset = "0x1D03170", Length = "0x10")]
	[CompilerGenerated]
	[Token(Token = "0x6000615")]
	public void set_worldPosition(Vector3 value) { }

	[Address(RVA = "0x1D035E0", Offset = "0x1D035E0", Length = "0x730")]
	[Token(Token = "0x6000641")]
	public virtual string ToString() { }

}

