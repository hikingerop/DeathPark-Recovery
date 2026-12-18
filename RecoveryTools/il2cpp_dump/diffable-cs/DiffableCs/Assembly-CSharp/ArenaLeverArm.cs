//Type is in global namespace

[Token(Token = "0x2000009")]
public class ArenaLeverArm : MonoBehaviour, IInteractiveItem, IInteractable
{
	[CompilerGenerated]
	[Token(Token = "0x200000A")]
	private sealed class <TurnOffCoroutine>d__29 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400002B")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400002C")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400002D")]
		public ArenaLeverArm <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400002E")]
		private float <elapsed>5__2; //Field offset: 0x28

		[Token(Token = "0x17000006")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE0EF48", Offset = "0xE0EF48", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000026")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000007")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE0EF88", Offset = "0xE0EF88", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000028")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE0EAF8", Offset = "0xE0EAF8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000023")]
		public <TurnOffCoroutine>d__29(int <>1__state) { }

		[Address(RVA = "0xE0ED60", Offset = "0xE0ED60", Length = "0x1E8")]
		[Token(Token = "0x6000025")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE0EF48", Offset = "0xE0EF48", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000026")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE0EF88", Offset = "0xE0EF88", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000028")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE0EF50", Offset = "0xE0EF50", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000027")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE0ED5C", Offset = "0xE0ED5C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000024")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200000B")]
	private sealed class <TurnOnCoroutine>d__27 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400002F")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000030")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000031")]
		public ArenaLeverArm <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000032")]
		private float <elapsed>5__2; //Field offset: 0x28

		[Token(Token = "0x17000008")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE0F1A8", Offset = "0xE0F1A8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600002C")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000009")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE0F1E8", Offset = "0xE0F1E8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600002E")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE0EA70", Offset = "0xE0EA70", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000029")]
		public <TurnOnCoroutine>d__27(int <>1__state) { }

		[Address(RVA = "0xE0EF94", Offset = "0xE0EF94", Length = "0x214")]
		[Token(Token = "0x600002B")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE0F1A8", Offset = "0xE0F1A8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600002C")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE0F1E8", Offset = "0xE0F1E8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600002E")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE0F1B0", Offset = "0xE0F1B0", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600002D")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE0EF90", Offset = "0xE0EF90", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600002A")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000017")]
	private Quaternion _offPosition; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000018")]
	private Quaternion _onPosition; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000019")]
	private float _durationLever; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400001A")]
	private float _durationOn; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400001B")]
	private float _durationOff; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400001C")]
	private float _angle; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400001D")]
	private bool _canUse; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400001E")]
	public string soundDown; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x400001F")]
	public string soundUp; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000020")]
	public PlayableDirector director; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000021")]
	public PlayableDirector directorPenny; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000022")]
	public GameObject clownInCage; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000023")]
	public GameObject pennyInCage; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000024")]
	public ArenaLeverArm doorCage1; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x4000025")]
	public ArenaLeverArm doorCage2; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x4000026")]
	public Transform target; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000027")]
	private Vector3 _targetOffPosition; //Field offset: 0xA0
	[FieldOffset(Offset = "0xAC")]
	[Token(Token = "0x4000028")]
	private Vector3 _targetOnPosition; //Field offset: 0xAC
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x4000029")]
	public float distance; //Field offset: 0xB8
	[CompilerGenerated]
	[FieldOffset(Offset = "0xBC")]
	[Token(Token = "0x400002A")]
	private bool <TurnedOn>k__BackingField; //Field offset: 0xBC

	[Token(Token = "0x17000005")]
	public private bool TurnedOn
	{
		[Address(RVA = "0xE0E2A0", Offset = "0xE0E2A0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000018")]
		 get { } //Length: 8
		[Address(RVA = "0xE0E2A8", Offset = "0xE0E2A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000019")]
		private set { } //Length: 8
	}

	[Address(RVA = "0xE0ED40", Offset = "0xE0ED40", Length = "0x1C")]
	[Token(Token = "0x6000022")]
	public ArenaLeverArm() { }

	[Address(RVA = "0xE0E2B0", Offset = "0xE0E2B0", Length = "0x2FC")]
	[Token(Token = "0x600001A")]
	private void Awake() { }

	[Address(RVA = "0xE0EB20", Offset = "0xE0EB20", Length = "0x220")]
	[Token(Token = "0x6000021")]
	private void CutsceneStopped(PlayableDirector obj) { }

	[Address(RVA = "0xE0E2A0", Offset = "0xE0E2A0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000018")]
	public bool get_TurnedOn() { }

	[Address(RVA = "0xE0E5AC", Offset = "0xE0E5AC", Length = "0x54")]
	[Token(Token = "0x600001B")]
	private void OnEnable() { }

	[Address(RVA = "0xE0E600", Offset = "0xE0E600", Length = "0x2C8")]
	[Token(Token = "0x600001C")]
	public override void Operate() { }

	[Address(RVA = "0xE0E2A8", Offset = "0xE0E2A8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000019")]
	private void set_TurnedOn(bool value) { }

	[Address(RVA = "0xE0E8C8", Offset = "0xE0E8C8", Length = "0xA4")]
	[Token(Token = "0x600001F")]
	public void TurnOff() { }

	[Address(RVA = "0xE0EA98", Offset = "0xE0EA98", Length = "0x60")]
	[IteratorStateMachine(typeof(<TurnOffCoroutine>d__29))]
	[Token(Token = "0x6000020")]
	private IEnumerator TurnOffCoroutine() { }

	[Address(RVA = "0xE0E96C", Offset = "0xE0E96C", Length = "0xA4")]
	[Token(Token = "0x600001D")]
	public void TurnOn() { }

	[Address(RVA = "0xE0EA10", Offset = "0xE0EA10", Length = "0x60")]
	[IteratorStateMachine(typeof(<TurnOnCoroutine>d__27))]
	[Token(Token = "0x600001E")]
	private IEnumerator TurnOnCoroutine() { }

}

