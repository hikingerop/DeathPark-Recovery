namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Pointer (1))]
[Token(Token = "0x2000227")]
public abstract class PointerEventBase : EventBase<T>, IPointerEvent, IPointerEventInternal, IPointerOrMouseEvent
{
	[Token(Token = "0x40008C2")]
	private const float k_DefaultButtonPressure = 0.5; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008DA")]
	private bool <UnityEngine.UIElements.IPointerEventInternal.triggeredByOS>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008D9")]
	private EventModifiers <modifiers>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008D8")]
	private Vector2 <radiusVariance>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008D7")]
	private Vector2 <radius>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008D6")]
	private PenStatus <penStatus>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008D5")]
	private float <twist>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008D4")]
	private float <tangentialPressure>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008D3")]
	private float <pressure>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008D2")]
	private int <clickCount>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008D1")]
	private float <deltaTime>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008D0")]
	private Vector3 <deltaPosition>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008DB")]
	private IMouseEvent <UnityEngine.UIElements.IPointerEventInternal.compatibilityMouseEvent>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008CF")]
	private Vector3 <localPosition>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008CD")]
	private int <pressedButtons>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008CC")]
	private int <button>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008CB")]
	private bool <isPrimary>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008CA")]
	private string <pointerType>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008C9")]
	private int <pointerId>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008C8")]
	private Vector2 m_Tilt; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008C7")]
	private bool m_TiltNeeded; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008C6")]
	private float m_AzimuthAngle; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008C5")]
	private float m_AltitudeAngle; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008C4")]
	private bool m_AzimuthNeedsConversion; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008C3")]
	private bool m_AltitudeNeedsConversion; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008CE")]
	private Vector3 <position>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008DC")]
	private int <UnityEngine.UIElements.IPointerEventInternal.displayIndex>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x170002D9")]
	public override bool actionKey
	{
		[Address(RVA = "0x102D414", Offset = "0x102D414", Length = "0x98")]
		[Token(Token = "0x6000F44")]
		 get { } //Length: 152
	}

	[Token(Token = "0x170002CD")]
	public override float altitudeAngle
	{
		[Address(RVA = "0x102D1D8", Offset = "0x102D1D8", Length = "0x6C")]
		[Token(Token = "0x6000F30")]
		 get { } //Length: 108
		[Address(RVA = "0x102D244", Offset = "0x102D244", Length = "0x10")]
		[Token(Token = "0x6000F31")]
		 set { } //Length: 16
	}

	[Token(Token = "0x170002D8")]
	public override bool altKey
	{
		[Address(RVA = "0x102D408", Offset = "0x102D408", Length = "0xC")]
		[Token(Token = "0x6000F43")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170002CE")]
	public override float azimuthAngle
	{
		[Address(RVA = "0x102D254", Offset = "0x102D254", Length = "0x40")]
		[Token(Token = "0x6000F32")]
		 get { } //Length: 64
		[Address(RVA = "0x102D294", Offset = "0x102D294", Length = "0x10")]
		[Token(Token = "0x6000F33")]
		 set { } //Length: 16
	}

	[Token(Token = "0x170002C4")]
	public override int button
	{
		[Address(RVA = "0x102D130", Offset = "0x102D130", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F1E")]
		 get { } //Length: 8
		[Address(RVA = "0x102D138", Offset = "0x102D138", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F1F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002CA")]
	public override int clickCount
	{
		[Address(RVA = "0x102D1A8", Offset = "0x102D1A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F2A")]
		 get { } //Length: 8
		[Address(RVA = "0x102D1B0", Offset = "0x102D1B0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F2B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002D7")]
	public override bool commandKey
	{
		[Address(RVA = "0x102D3FC", Offset = "0x102D3FC", Length = "0xC")]
		[Token(Token = "0x6000F42")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170002D6")]
	public override bool ctrlKey
	{
		[Address(RVA = "0x102D3F0", Offset = "0x102D3F0", Length = "0xC")]
		[Token(Token = "0x6000F41")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170002DD")]
	public internal virtual IEventHandler currentTarget
	{
		[Address(RVA = "0x102D8A8", Offset = "0x102D8A8", Length = "0x14")]
		[Token(Token = "0x6000F4C")]
		 get { } //Length: 20
		[Address(RVA = "0x102D8BC", Offset = "0x102D8BC", Length = "0xC4")]
		[Token(Token = "0x6000F4D")]
		internal set { } //Length: 196
	}

	[Token(Token = "0x170002C8")]
	public override Vector3 deltaPosition
	{
		[Address(RVA = "0x102D180", Offset = "0x102D180", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F26")]
		 get { } //Length: 12
		[Address(RVA = "0x102D18C", Offset = "0x102D18C", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F27")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170002C9")]
	public override float deltaTime
	{
		[Address(RVA = "0x102D198", Offset = "0x102D198", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F28")]
		 get { } //Length: 8
		[Address(RVA = "0x102D1A0", Offset = "0x102D1A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F29")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002C3")]
	public override bool isPrimary
	{
		[Address(RVA = "0x102D120", Offset = "0x102D120", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F1C")]
		 get { } //Length: 8
		[Address(RVA = "0x102D128", Offset = "0x102D128", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F1D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002C7")]
	public override Vector3 localPosition
	{
		[Address(RVA = "0x102D168", Offset = "0x102D168", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F24")]
		 get { } //Length: 12
		[Address(RVA = "0x102D174", Offset = "0x102D174", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F25")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170002D4")]
	public override EventModifiers modifiers
	{
		[Address(RVA = "0x102D3D4", Offset = "0x102D3D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F3E")]
		 get { } //Length: 8
		[Address(RVA = "0x102D3DC", Offset = "0x102D3DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F3F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002D1")]
	public override PenStatus penStatus
	{
		[Address(RVA = "0x102D3A4", Offset = "0x102D3A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F38")]
		 get { } //Length: 8
		[Address(RVA = "0x102D3AC", Offset = "0x102D3AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F39")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002C1")]
	public override int pointerId
	{
		[Address(RVA = "0x102D100", Offset = "0x102D100", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F18")]
		 get { } //Length: 8
		[Address(RVA = "0x102D108", Offset = "0x102D108", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F19")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002C2")]
	public override string pointerType
	{
		[Address(RVA = "0x102D110", Offset = "0x102D110", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F1A")]
		 get { } //Length: 8
		[Address(RVA = "0x102D118", Offset = "0x102D118", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F1B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002C6")]
	public override Vector3 position
	{
		[Address(RVA = "0x102D150", Offset = "0x102D150", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F22")]
		 get { } //Length: 12
		[Address(RVA = "0x102D15C", Offset = "0x102D15C", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000F23")]
		 set { } //Length: 12
	}

	[Token(Token = "0x170002C5")]
	public override int pressedButtons
	{
		[Address(RVA = "0x102D140", Offset = "0x102D140", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F20")]
		 get { } //Length: 8
		[Address(RVA = "0x102D148", Offset = "0x102D148", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F21")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002CB")]
	public override float pressure
	{
		[Address(RVA = "0x102D1B8", Offset = "0x102D1B8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F2C")]
		 get { } //Length: 8
		[Address(RVA = "0x102D1C0", Offset = "0x102D1C0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F2D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002D2")]
	public override Vector2 radius
	{
		[Address(RVA = "0x102D3B4", Offset = "0x102D3B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F3A")]
		 get { } //Length: 8
		[Address(RVA = "0x102D3BC", Offset = "0x102D3BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F3B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002D3")]
	public override Vector2 radiusVariance
	{
		[Address(RVA = "0x102D3C4", Offset = "0x102D3C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F3C")]
		 get { } //Length: 8
		[Address(RVA = "0x102D3CC", Offset = "0x102D3CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F3D")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002D5")]
	public override bool shiftKey
	{
		[Address(RVA = "0x102D3E4", Offset = "0x102D3E4", Length = "0xC")]
		[Token(Token = "0x6000F40")]
		 get { } //Length: 12
	}

	[Token(Token = "0x170002CC")]
	public override float tangentialPressure
	{
		[Address(RVA = "0x102D1C8", Offset = "0x102D1C8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F2E")]
		 get { } //Length: 8
		[Address(RVA = "0x102D1D0", Offset = "0x102D1D0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F2F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002D0")]
	public override Vector2 tilt
	{
		[Address(RVA = "0x102D2B4", Offset = "0x102D2B4", Length = "0xE0")]
		[Token(Token = "0x6000F36")]
		 get { } //Length: 224
		[Address(RVA = "0x102D394", Offset = "0x102D394", Length = "0x10")]
		[Token(Token = "0x6000F37")]
		 set { } //Length: 16
	}

	[Token(Token = "0x170002CF")]
	public override float twist
	{
		[Address(RVA = "0x102D2A4", Offset = "0x102D2A4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F34")]
		 get { } //Length: 8
		[Address(RVA = "0x102D2AC", Offset = "0x102D2AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F35")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170002DB")]
	private override IMouseEvent UnityEngine.UIElements.IPointerEventInternal.compatibilityMouseEvent
	{
		[Address(RVA = "0x102D4BC", Offset = "0x102D4BC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F47")]
		private get { } //Length: 8
		[Address(RVA = "0x102D4C4", Offset = "0x102D4C4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F48")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170002DC")]
	private override int UnityEngine.UIElements.IPointerEventInternal.displayIndex
	{
		[Address(RVA = "0x102D4CC", Offset = "0x102D4CC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F49")]
		private set { } //Length: 8
	}

	[Token(Token = "0x170002DA")]
	private override bool UnityEngine.UIElements.IPointerEventInternal.triggeredByOS
	{
		[Address(RVA = "0x102D4AC", Offset = "0x102D4AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F45")]
		private get { } //Length: 8
		[Address(RVA = "0x102D4B4", Offset = "0x102D4B4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000F46")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x10313F0", Offset = "0x10313F0", Length = "0x74")]
	[Token(Token = "0x6000F5D")]
	protected PointerEventBase`1() { }

	[Address(RVA = "0x102DAB8", Offset = "0x102DAB8", Length = "0x78")]
	[Token(Token = "0x6000F51")]
	private static Vector2 AzimuthAndAlitutudeToTilt(float altitude, float azimuth) { }

	[Address(RVA = "0x10313E0", Offset = "0x10313E0", Length = "0x10")]
	[Token(Token = "0x6000F5C")]
	internal virtual void Dispatch(BaseVisualElementPanel panel) { }

	[Address(RVA = "0x102D414", Offset = "0x102D414", Length = "0x98")]
	[Token(Token = "0x6000F44")]
	public override bool get_actionKey() { }

	[Address(RVA = "0x102D1D8", Offset = "0x102D1D8", Length = "0x6C")]
	[Token(Token = "0x6000F30")]
	public override float get_altitudeAngle() { }

	[Address(RVA = "0x102D408", Offset = "0x102D408", Length = "0xC")]
	[Token(Token = "0x6000F43")]
	public override bool get_altKey() { }

	[Address(RVA = "0x102D254", Offset = "0x102D254", Length = "0x40")]
	[Token(Token = "0x6000F32")]
	public override float get_azimuthAngle() { }

	[Address(RVA = "0x102D130", Offset = "0x102D130", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F1E")]
	public override int get_button() { }

	[Address(RVA = "0x102D1A8", Offset = "0x102D1A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F2A")]
	public override int get_clickCount() { }

	[Address(RVA = "0x102D3FC", Offset = "0x102D3FC", Length = "0xC")]
	[Token(Token = "0x6000F42")]
	public override bool get_commandKey() { }

	[Address(RVA = "0x102D3F0", Offset = "0x102D3F0", Length = "0xC")]
	[Token(Token = "0x6000F41")]
	public override bool get_ctrlKey() { }

	[Address(RVA = "0x102D8A8", Offset = "0x102D8A8", Length = "0x14")]
	[Token(Token = "0x6000F4C")]
	public virtual IEventHandler get_currentTarget() { }

	[Address(RVA = "0x102D180", Offset = "0x102D180", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F26")]
	public override Vector3 get_deltaPosition() { }

	[Address(RVA = "0x102D198", Offset = "0x102D198", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F28")]
	public override float get_deltaTime() { }

	[Address(RVA = "0x102D120", Offset = "0x102D120", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F1C")]
	public override bool get_isPrimary() { }

	[Address(RVA = "0x102D168", Offset = "0x102D168", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F24")]
	public override Vector3 get_localPosition() { }

	[Address(RVA = "0x102D3D4", Offset = "0x102D3D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F3E")]
	public override EventModifiers get_modifiers() { }

	[Address(RVA = "0x102D3A4", Offset = "0x102D3A4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F38")]
	public override PenStatus get_penStatus() { }

	[Address(RVA = "0x102D100", Offset = "0x102D100", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F18")]
	public override int get_pointerId() { }

	[Address(RVA = "0x102D110", Offset = "0x102D110", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F1A")]
	public override string get_pointerType() { }

	[Address(RVA = "0x102D150", Offset = "0x102D150", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F22")]
	public override Vector3 get_position() { }

	[Address(RVA = "0x102D140", Offset = "0x102D140", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F20")]
	public override int get_pressedButtons() { }

	[Address(RVA = "0x102D1B8", Offset = "0x102D1B8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F2C")]
	public override float get_pressure() { }

	[Address(RVA = "0x102D3B4", Offset = "0x102D3B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F3A")]
	public override Vector2 get_radius() { }

	[Address(RVA = "0x102D3C4", Offset = "0x102D3C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F3C")]
	public override Vector2 get_radiusVariance() { }

	[Address(RVA = "0x102D3E4", Offset = "0x102D3E4", Length = "0xC")]
	[Token(Token = "0x6000F40")]
	public override bool get_shiftKey() { }

	[Address(RVA = "0x102D1C8", Offset = "0x102D1C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F2E")]
	public override float get_tangentialPressure() { }

	[Address(RVA = "0x102D2B4", Offset = "0x102D2B4", Length = "0xE0")]
	[Token(Token = "0x6000F36")]
	public override Vector2 get_tilt() { }

	[Address(RVA = "0x102D2A4", Offset = "0x102D2A4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F34")]
	public override float get_twist() { }

	[Address(RVA = "0x102DB6C", Offset = "0x102DB6C", Length = "0xA2C")]
	[Token(Token = "0x6000F53")]
	public static T GetPooled(Event systemEvent) { }

	[Address(RVA = "0x102E598", Offset = "0x102E598", Length = "0x43C")]
	[Token(Token = "0x6000F54")]
	internal static T GetPooled(EventType eventType, Vector3 mousePosition, Vector2 delta, int button, int clickCount, EventModifiers modifiers, int displayIndex) { }

	[Address(RVA = "0x102E9D4", Offset = "0x102E9D4", Length = "0x6B4")]
	[Token(Token = "0x6000F55")]
	internal static T GetPooled(Touch touch, EventModifiers modifiers, int displayIndex) { }

	[Address(RVA = "0x102F088", Offset = "0x102F088", Length = "0x5F8")]
	[Token(Token = "0x6000F56")]
	internal static T GetPooled(PenData pen, EventModifiers modifiers, int displayIndex) { }

	[Address(RVA = "0x102F680", Offset = "0x102F680", Length = "0xBB0")]
	[Token(Token = "0x6000F57")]
	internal static T GetPooled(PointerEvent pointerEvent, Vector2 position, Vector2 deltaPosition, int pointerId, float deltaTime) { }

	[Address(RVA = "0x1030230", Offset = "0x1030230", Length = "0x180")]
	[Token(Token = "0x6000F58")]
	internal static T GetPooled(IPointerEvent triggerEvent, Vector2 position, int pointerId) { }

	[Address(RVA = "0x10303B0", Offset = "0x10303B0", Length = "0xBCC")]
	[Token(Token = "0x6000F59")]
	public static T GetPooled(IPointerEvent triggerEvent) { }

	[Address(RVA = "0x102D4D4", Offset = "0x102D4D4", Length = "0x2C")]
	[Token(Token = "0x6000F4A")]
	protected virtual void Init() { }

	[Address(RVA = "0x102D980", Offset = "0x102D980", Length = "0x48")]
	[Token(Token = "0x6000F4E")]
	private static bool IsMouse(Event systemEvent) { }

	[Address(RVA = "0x102D9C8", Offset = "0x102D9C8", Length = "0x48")]
	[Token(Token = "0x6000F4F")]
	private static bool IsTouch(Event systemEvent) { }

	[Address(RVA = "0x102D500", Offset = "0x102D500", Length = "0x3A8")]
	[Token(Token = "0x6000F4B")]
	private void LocalInit() { }

	[Address(RVA = "0x10311C8", Offset = "0x10311C8", Length = "0x218")]
	[Token(Token = "0x6000F5B")]
	protected private virtual void PostDispatch(IPanel panel) { }

	[Address(RVA = "0x1030F7C", Offset = "0x1030F7C", Length = "0x24C")]
	[Token(Token = "0x6000F5A")]
	protected private virtual void PreDispatch(IPanel panel) { }

	[Address(RVA = "0x102D244", Offset = "0x102D244", Length = "0x10")]
	[Token(Token = "0x6000F31")]
	protected void set_altitudeAngle(float value) { }

	[Address(RVA = "0x102D294", Offset = "0x102D294", Length = "0x10")]
	[Token(Token = "0x6000F33")]
	protected void set_azimuthAngle(float value) { }

	[Address(RVA = "0x102D138", Offset = "0x102D138", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F1F")]
	protected void set_button(int value) { }

	[Address(RVA = "0x102D1B0", Offset = "0x102D1B0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F2B")]
	protected void set_clickCount(int value) { }

	[Address(RVA = "0x102D8BC", Offset = "0x102D8BC", Length = "0xC4")]
	[Token(Token = "0x6000F4D")]
	internal virtual void set_currentTarget(IEventHandler value) { }

	[Address(RVA = "0x102D18C", Offset = "0x102D18C", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F27")]
	protected void set_deltaPosition(Vector3 value) { }

	[Address(RVA = "0x102D1A0", Offset = "0x102D1A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F29")]
	protected void set_deltaTime(float value) { }

	[Address(RVA = "0x102D128", Offset = "0x102D128", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F1D")]
	protected void set_isPrimary(bool value) { }

	[Address(RVA = "0x102D174", Offset = "0x102D174", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F25")]
	protected void set_localPosition(Vector3 value) { }

	[Address(RVA = "0x102D3DC", Offset = "0x102D3DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F3F")]
	protected void set_modifiers(EventModifiers value) { }

	[Address(RVA = "0x102D3AC", Offset = "0x102D3AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F39")]
	protected void set_penStatus(PenStatus value) { }

	[Address(RVA = "0x102D108", Offset = "0x102D108", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F19")]
	protected void set_pointerId(int value) { }

	[Address(RVA = "0x102D118", Offset = "0x102D118", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F1B")]
	protected void set_pointerType(string value) { }

	[Address(RVA = "0x102D15C", Offset = "0x102D15C", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000F23")]
	protected void set_position(Vector3 value) { }

	[Address(RVA = "0x102D148", Offset = "0x102D148", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F21")]
	protected void set_pressedButtons(int value) { }

	[Address(RVA = "0x102D1C0", Offset = "0x102D1C0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F2D")]
	protected void set_pressure(float value) { }

	[Address(RVA = "0x102D3BC", Offset = "0x102D3BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F3B")]
	protected void set_radius(Vector2 value) { }

	[Address(RVA = "0x102D3CC", Offset = "0x102D3CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F3D")]
	protected void set_radiusVariance(Vector2 value) { }

	[Address(RVA = "0x102D1D0", Offset = "0x102D1D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F2F")]
	protected void set_tangentialPressure(float value) { }

	[Address(RVA = "0x102D394", Offset = "0x102D394", Length = "0x10")]
	[Token(Token = "0x6000F37")]
	protected void set_tilt(Vector2 value) { }

	[Address(RVA = "0x102D2AC", Offset = "0x102D2AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F35")]
	protected void set_twist(float value) { }

	[Address(RVA = "0x102DB30", Offset = "0x102DB30", Length = "0x3C")]
	[Token(Token = "0x6000F52")]
	private static float TiltToAltitude(Vector2 tilt) { }

	[Address(RVA = "0x102DA10", Offset = "0x102DA10", Length = "0xA8")]
	[Token(Token = "0x6000F50")]
	private static float TiltToAzimuth(Vector2 tilt) { }

	[Address(RVA = "0x102D4BC", Offset = "0x102D4BC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F47")]
	private override IMouseEvent UnityEngine.UIElements.IPointerEventInternal.get_compatibilityMouseEvent() { }

	[Address(RVA = "0x102D4AC", Offset = "0x102D4AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F45")]
	private override bool UnityEngine.UIElements.IPointerEventInternal.get_triggeredByOS() { }

	[Address(RVA = "0x102D4C4", Offset = "0x102D4C4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F48")]
	private override void UnityEngine.UIElements.IPointerEventInternal.set_compatibilityMouseEvent(IMouseEvent value) { }

	[Address(RVA = "0x102D4CC", Offset = "0x102D4CC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F49")]
	private override void UnityEngine.UIElements.IPointerEventInternal.set_displayIndex(int value) { }

	[Address(RVA = "0x102D4B4", Offset = "0x102D4B4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000F46")]
	private override void UnityEngine.UIElements.IPointerEventInternal.set_triggeredByOS(bool value) { }

}

