namespace UnityEngine.UIElements.Experimental;

[Token(Token = "0x20005F5")]
public sealed class ValueAnimation : IValueAnimationUpdate
{
	[CompilerGenerated]
	[Token(Token = "0x20005F6")]
	private sealed class <>c
	{
		[Token(Token = "0x40015F0")]
		public static readonly <>c<T> <>9; //Field offset: 0x0

		[Address(RVA = "0xF6817C", Offset = "0xF6817C", Length = "0xD8")]
		[Token(Token = "0x600298F")]
		private static <>c() { }

		[Address(RVA = "0xF68254", Offset = "0xF68254", Length = "0x8")]
		[Token(Token = "0x6002990")]
		public <>c() { }

		[Address(RVA = "0xF6825C", Offset = "0xF6825C", Length = "0x48")]
		[Token(Token = "0x6002991")]
		internal ValueAnimation<T> <.cctor>b__67_0() { }

	}

	[Token(Token = "0x40015E8")]
	private static ObjectPool<ValueAnimation`1<T>> sObjectPool; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015E1")]
	private long m_StartTimeMs; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015E2")]
	private int m_DurationMs; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015E3")]
	private Func<Single, Single> <easingCurve>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015E4")]
	private bool <isRunning>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015E5")]
	private Action <onAnimationCompleted>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015E6")]
	private bool <autoRecycle>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015E7")]
	private bool <recycled>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015E9")]
	private VisualElement <owner>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015EA")]
	private Action<VisualElement, T> <valueUpdated>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015EB")]
	private Func<VisualElement, T> <initialValue>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015EC")]
	private Func<T, T, Single, T> <interpolator>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015ED")]
	private T _from; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015EE")]
	private bool fromValueSet; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40015EF")]
	private T <to>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000AB7")]
	public bool autoRecycle
	{
		[Address(RVA = "0x1085AB8", Offset = "0x1085AB8", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6002972")]
		 get { } //Length: 40
		[Address(RVA = "0x1085AE0", Offset = "0x1085AE0", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6002973")]
		 set { } //Length: 72
	}

	[Token(Token = "0x17000AB3")]
	public override int durationMs
	{
		[Address(RVA = "0x10858F4", Offset = "0x10858F4", Length = "0x28")]
		[Token(Token = "0x600296A")]
		 get { } //Length: 40
		[Address(RVA = "0x108591C", Offset = "0x108591C", Length = "0x4C")]
		[Token(Token = "0x600296B")]
		 set { } //Length: 76
	}

	[Token(Token = "0x17000AB4")]
	public Func<Single, Single> easingCurve
	{
		[Address(RVA = "0x1085968", Offset = "0x1085968", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x600296C")]
		 get { } //Length: 40
		[Address(RVA = "0x1085990", Offset = "0x1085990", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x600296D")]
		 set { } //Length: 72
	}

	[Token(Token = "0x17000ABD")]
	public T from
	{
		[Address(RVA = "0x1085D58", Offset = "0x1085D58", Length = "0x1EC")]
		[Token(Token = "0x600297E")]
		 get { } //Length: 492
		[Address(RVA = "0x1085F44", Offset = "0x1085F44", Length = "0xF8")]
		[Token(Token = "0x600297F")]
		 set { } //Length: 248
	}

	[Token(Token = "0x17000ABB")]
	public Func<VisualElement, T> initialValue
	{
		[Address(RVA = "0x1085C78", Offset = "0x1085C78", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x600297A")]
		 get { } //Length: 40
		[Address(RVA = "0x1085CA0", Offset = "0x1085CA0", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x600297B")]
		 set { } //Length: 72
	}

	[Token(Token = "0x17000ABC")]
	public Func<T, T, Single, T> interpolator
	{
		[Address(RVA = "0x1085CE8", Offset = "0x1085CE8", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x600297C")]
		 get { } //Length: 40
		[Address(RVA = "0x1085D10", Offset = "0x1085D10", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x600297D")]
		 set { } //Length: 72
	}

	[Token(Token = "0x17000AB5")]
	public private override bool isRunning
	{
		[Address(RVA = "0x10859D8", Offset = "0x10859D8", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x600296E")]
		 get { } //Length: 40
		[Address(RVA = "0x1085A00", Offset = "0x1085A00", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x600296F")]
		private set { } //Length: 72
	}

	[Token(Token = "0x17000AB6")]
	public Action onAnimationCompleted
	{
		[Address(RVA = "0x1085A48", Offset = "0x1085A48", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6002970")]
		 get { } //Length: 40
		[Address(RVA = "0x1085A70", Offset = "0x1085A70", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6002971")]
		 set { } //Length: 72
	}

	[Token(Token = "0x17000AB9")]
	private VisualElement owner
	{
		[Address(RVA = "0x1085B98", Offset = "0x1085B98", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6002976")]
		private get { } //Length: 40
		[Address(RVA = "0x1085BC0", Offset = "0x1085BC0", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6002977")]
		private set { } //Length: 72
	}

	[Token(Token = "0x17000AB8")]
	private bool recycled
	{
		[Address(RVA = "0x1085B28", Offset = "0x1085B28", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6002974")]
		private get { } //Length: 40
		[Address(RVA = "0x1085B50", Offset = "0x1085B50", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6002975")]
		private set { } //Length: 72
	}

	[Token(Token = "0x17000ABE")]
	public T to
	{
		[Address(RVA = "0x108603C", Offset = "0x108603C", Length = "0x44")]
		[CompilerGenerated]
		[Token(Token = "0x6002980")]
		 get { } //Length: 68
		[Address(RVA = "0x1086080", Offset = "0x1086080", Length = "0xB4")]
		[CompilerGenerated]
		[Token(Token = "0x6002981")]
		 set { } //Length: 180
	}

	[Token(Token = "0x17000ABA")]
	public Action<VisualElement, T> valueUpdated
	{
		[Address(RVA = "0x1085C08", Offset = "0x1085C08", Length = "0x28")]
		[CompilerGenerated]
		[Token(Token = "0x6002978")]
		 get { } //Length: 40
		[Address(RVA = "0x1085C30", Offset = "0x1085C30", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6002979")]
		 set { } //Length: 72
	}

	[Address(RVA = "0x1087130", Offset = "0x1087130", Length = "0x1F8")]
	[Token(Token = "0x600298E")]
	private static ValueAnimation`1() { }

	[Address(RVA = "0x1086134", Offset = "0x1086134", Length = "0x64")]
	[Token(Token = "0x6002982")]
	public ValueAnimation`1() { }

	[Address(RVA = "0x1086EB8", Offset = "0x1086EB8", Length = "0x80")]
	[Token(Token = "0x600298B")]
	private void CheckNotRecycled() { }

	[Address(RVA = "0x1086F38", Offset = "0x1086F38", Length = "0x1A0")]
	[Token(Token = "0x600298C")]
	public static ValueAnimation<T> Create(VisualElement e, Func<T, T, Single, T> interpolator) { }

	[Address(RVA = "0x1085AB8", Offset = "0x1085AB8", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x6002972")]
	public bool get_autoRecycle() { }

	[Address(RVA = "0x10858F4", Offset = "0x10858F4", Length = "0x28")]
	[Token(Token = "0x600296A")]
	public override int get_durationMs() { }

	[Address(RVA = "0x1085968", Offset = "0x1085968", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x600296C")]
	public Func<Single, Single> get_easingCurve() { }

	[Address(RVA = "0x1085D58", Offset = "0x1085D58", Length = "0x1EC")]
	[Token(Token = "0x600297E")]
	public T get_from() { }

	[Address(RVA = "0x1085C78", Offset = "0x1085C78", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x600297A")]
	public Func<VisualElement, T> get_initialValue() { }

	[Address(RVA = "0x1085CE8", Offset = "0x1085CE8", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x600297C")]
	public Func<T, T, Single, T> get_interpolator() { }

	[Address(RVA = "0x10859D8", Offset = "0x10859D8", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x600296E")]
	public override bool get_isRunning() { }

	[Address(RVA = "0x1085A48", Offset = "0x1085A48", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x6002970")]
	public Action get_onAnimationCompleted() { }

	[Address(RVA = "0x1085B98", Offset = "0x1085B98", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x6002976")]
	private VisualElement get_owner() { }

	[Address(RVA = "0x1085B28", Offset = "0x1085B28", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x6002974")]
	private bool get_recycled() { }

	[Address(RVA = "0x108603C", Offset = "0x108603C", Length = "0x44")]
	[CompilerGenerated]
	[Token(Token = "0x6002980")]
	public T get_to() { }

	[Address(RVA = "0x1085C08", Offset = "0x1085C08", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x6002978")]
	public Action<VisualElement, T> get_valueUpdated() { }

	[Address(RVA = "0x10870D8", Offset = "0x10870D8", Length = "0x58")]
	[Token(Token = "0x600298D")]
	public ValueAnimation<T> KeepAlive() { }

	[Address(RVA = "0x1086424", Offset = "0x1086424", Length = "0x16C")]
	[Token(Token = "0x6002985")]
	public override void Recycle() { }

	[Address(RVA = "0x1086D38", Offset = "0x1086D38", Length = "0x90")]
	[Token(Token = "0x6002989")]
	private void Register() { }

	[Address(RVA = "0x1085AE0", Offset = "0x1085AE0", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6002973")]
	public void set_autoRecycle(bool value) { }

	[Address(RVA = "0x108591C", Offset = "0x108591C", Length = "0x4C")]
	[Token(Token = "0x600296B")]
	public override void set_durationMs(int value) { }

	[Address(RVA = "0x1085990", Offset = "0x1085990", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x600296D")]
	public void set_easingCurve(Func<Single, Single> value) { }

	[Address(RVA = "0x1085F44", Offset = "0x1085F44", Length = "0xF8")]
	[Token(Token = "0x600297F")]
	public void set_from(T value) { }

	[Address(RVA = "0x1085CA0", Offset = "0x1085CA0", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x600297B")]
	public void set_initialValue(Func<VisualElement, T> value) { }

	[Address(RVA = "0x1085D10", Offset = "0x1085D10", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x600297D")]
	public void set_interpolator(Func<T, T, Single, T> value) { }

	[Address(RVA = "0x1085A00", Offset = "0x1085A00", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x600296F")]
	private void set_isRunning(bool value) { }

	[Address(RVA = "0x1085A70", Offset = "0x1085A70", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6002971")]
	public void set_onAnimationCompleted(Action value) { }

	[Address(RVA = "0x1085BC0", Offset = "0x1085BC0", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6002977")]
	private void set_owner(VisualElement value) { }

	[Address(RVA = "0x1085B50", Offset = "0x1085B50", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6002975")]
	private void set_recycled(bool value) { }

	[Address(RVA = "0x1086080", Offset = "0x1086080", Length = "0xB4")]
	[CompilerGenerated]
	[Token(Token = "0x6002981")]
	public void set_to(T value) { }

	[Address(RVA = "0x1085C30", Offset = "0x1085C30", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6002979")]
	public void set_valueUpdated(Action<VisualElement, T> value) { }

	[Address(RVA = "0x10868F8", Offset = "0x10868F8", Length = "0x3B0")]
	[Token(Token = "0x6002987")]
	private void SetDefaultValues() { }

	[Address(RVA = "0x1086DC8", Offset = "0x1086DC8", Length = "0xF0")]
	[Token(Token = "0x600298A")]
	internal void SetOwner(VisualElement e) { }

	[Address(RVA = "0x1086198", Offset = "0x1086198", Length = "0x128")]
	[Token(Token = "0x6002983")]
	public override void Start() { }

	[Address(RVA = "0x10862C0", Offset = "0x10862C0", Length = "0x164")]
	[Token(Token = "0x6002984")]
	public override void Stop() { }

	[Address(RVA = "0x1086590", Offset = "0x1086590", Length = "0x368")]
	[Token(Token = "0x6002986")]
	private override void UnityEngine.UIElements.Experimental.IValueAnimationUpdate.Tick(long currentTimeMs) { }

	[Address(RVA = "0x1086CA8", Offset = "0x1086CA8", Length = "0x90")]
	[Token(Token = "0x6002988")]
	private void Unregister() { }

}

