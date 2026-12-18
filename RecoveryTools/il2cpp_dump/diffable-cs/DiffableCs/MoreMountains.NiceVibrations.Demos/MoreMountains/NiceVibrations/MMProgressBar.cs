namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200001E")]
public class MMProgressBar : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000022")]
	private sealed class <BumpCoroutine>d__49 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400010D")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400010E")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400010F")]
		public MMProgressBar <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000110")]
		private float <journey>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000111")]
		private float <currentDeltaTime>5__3; //Field offset: 0x2C

		[Token(Token = "0x1700000D")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x11203C0", Offset = "0x11203C0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000AD")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700000E")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1120400", Offset = "0x1120400", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000AF")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x111FE18", Offset = "0x111FE18", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60000AA")]
		public <BumpCoroutine>d__49(int <>1__state) { }

		[Address(RVA = "0x1120160", Offset = "0x1120160", Length = "0x260")]
		[Token(Token = "0x60000AC")]
		private override bool MoveNext() { }

		[Address(RVA = "0x11203C0", Offset = "0x11203C0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000AD")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1120400", Offset = "0x1120400", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000AF")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x11203C8", Offset = "0x11203C8", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60000AE")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x112015C", Offset = "0x112015C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60000AB")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000020")]
	internal enum BarDirections
	{
		LeftToRight = 0,
		RightToLeft = 1,
		UpToDown = 2,
		DownToUp = 3,
	}

	[Token(Token = "0x200001F")]
	internal enum FillModes
	{
		LocalScale = 0,
		FillAmount = 1,
		Width = 2,
		Height = 3,
	}

	[Token(Token = "0x2000021")]
	internal enum TimeScales
	{
		UnscaledTime = 0,
		Time = 1,
	}

	[FieldOffset(Offset = "0x20")]
	[Header("General Settings")]
	[Token(Token = "0x40000DC")]
	public float StartValue; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40000DD")]
	public float EndValue; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40000DE")]
	public BarDirections BarDirection; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40000DF")]
	public FillModes FillMode; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40000E0")]
	public TimeScales TimeScale; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Header("Foreground Bar Settings")]
	[Token(Token = "0x40000E1")]
	public bool LerpForegroundBar; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40000E2")]
	public float LerpForegroundBarSpeed; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Header("Delayed Bar Settings")]
	[Token(Token = "0x40000E3")]
	public float Delay; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40000E4")]
	public bool LerpDelayedBar; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40000E5")]
	public float LerpDelayedBarSpeed; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Header("Bindings")]
	[Token(Token = "0x40000E6")]
	public string PlayerID; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40000E7")]
	public Transform DelayedBar; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40000E8")]
	public Transform ForegroundBar; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Header("Bump")]
	[Token(Token = "0x40000E9")]
	public bool BumpScaleOnChange; //Field offset: 0x60
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x40000EA")]
	public bool BumpOnIncrease; //Field offset: 0x61
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x40000EB")]
	public float BumpDuration; //Field offset: 0x64
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40000EC")]
	public bool ChangeColorWhenBumping; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40000ED")]
	public Color BumpColor; //Field offset: 0x6C
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40000EE")]
	public AnimationCurve BumpAnimationCurve; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40000EF")]
	public AnimationCurve BumpColorAnimationCurve; //Field offset: 0x88
	[CompilerGenerated]
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40000F0")]
	private bool <Bumping>k__BackingField; //Field offset: 0x90
	[FieldOffset(Offset = "0x91")]
	[Header("Realtime")]
	[Token(Token = "0x40000F1")]
	public bool AutoUpdating; //Field offset: 0x91
	[FieldOffset(Offset = "0x94")]
	[Range(0, 1)]
	[Token(Token = "0x40000F2")]
	public float BarProgress; //Field offset: 0x94
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40000F3")]
	protected float _targetFill; //Field offset: 0x98
	[FieldOffset(Offset = "0x9C")]
	[Token(Token = "0x40000F4")]
	protected Vector3 _targetLocalScale; //Field offset: 0x9C
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40000F5")]
	protected float _newPercent; //Field offset: 0xA8
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x40000F6")]
	protected float _lastPercent; //Field offset: 0xAC
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40000F7")]
	protected float _lastUpdateTimestamp; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB4")]
	[Token(Token = "0x40000F8")]
	protected bool _bump; //Field offset: 0xB4
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40000F9")]
	protected Color _initialColor; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40000FA")]
	protected Vector3 _initialScale; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD4")]
	[Token(Token = "0x40000FB")]
	protected Vector3 _newScale; //Field offset: 0xD4
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x40000FC")]
	protected Image _foregroundImage; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x40000FD")]
	protected Image _delayedImage; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x40000FE")]
	protected bool _initialized; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF4")]
	[Token(Token = "0x40000FF")]
	protected Vector2 _initialFrontBarSize; //Field offset: 0xF4

	[Token(Token = "0x1700000C")]
	public bool Bumping
	{
		[Address(RVA = "0x111F440", Offset = "0x111F440", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600009E")]
		 get { } //Length: 8
		[Address(RVA = "0x111F448", Offset = "0x111F448", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600009F")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x111FE5C", Offset = "0x111FE5C", Length = "0x300")]
	[Token(Token = "0x60000A9")]
	public MMProgressBar() { }

	[Address(RVA = "0x111F5BC", Offset = "0x111F5BC", Length = "0x5C")]
	[Token(Token = "0x60000A2")]
	protected override void AutoUpdate() { }

	[Address(RVA = "0x111FD40", Offset = "0x111FD40", Length = "0x78")]
	[Token(Token = "0x60000A6")]
	public override void Bump() { }

	[Address(RVA = "0x111FDB8", Offset = "0x111FDB8", Length = "0x60")]
	[IteratorStateMachine(typeof(<BumpCoroutine>d__49))]
	[Token(Token = "0x60000A7")]
	protected override IEnumerator BumpCoroutine() { }

	[Address(RVA = "0x111F440", Offset = "0x111F440", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600009E")]
	public bool get_Bumping() { }

	[Address(RVA = "0x111FE40", Offset = "0x111FE40", Length = "0x1C")]
	[Token(Token = "0x60000A8")]
	protected override float Remap(float x, float A, float B, float C, float D) { }

	[Address(RVA = "0x111F448", Offset = "0x111F448", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600009F")]
	protected void set_Bumping(bool value) { }

	[Address(RVA = "0x111F450", Offset = "0x111F450", Length = "0x134")]
	[Token(Token = "0x60000A0")]
	protected override void Start() { }

	[Address(RVA = "0x111F584", Offset = "0x111F584", Length = "0x38")]
	[Token(Token = "0x60000A1")]
	protected override void Update() { }

	[Address(RVA = "0x111FCCC", Offset = "0x111FCCC", Length = "0x74")]
	[Token(Token = "0x60000A5")]
	public override void UpdateBar(float currentValue, float minValue, float maxValue) { }

	[Address(RVA = "0x111FA2C", Offset = "0x111FA2C", Length = "0x2A0")]
	[Token(Token = "0x60000A4")]
	protected override void UpdateDelayedBar() { }

	[Address(RVA = "0x111F618", Offset = "0x111F618", Length = "0x414")]
	[Token(Token = "0x60000A3")]
	protected override void UpdateFrontBar() { }

}

