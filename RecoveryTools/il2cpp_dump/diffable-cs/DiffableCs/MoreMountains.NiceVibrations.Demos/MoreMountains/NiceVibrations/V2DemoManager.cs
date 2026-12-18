namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200002D")]
public class V2DemoManager : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200002E")]
	private sealed class <TransitionCoroutine>d__16 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000170")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000171")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000172")]
		public V2DemoManager <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000173")]
		public int previous; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000174")]
		public int next; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000175")]
		public bool goingRight; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000176")]
		private float <timeSpent>5__2; //Field offset: 0x34

		[Token(Token = "0x17000015")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x11233C4", Offset = "0x11233C4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000F6")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000016")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1123404", Offset = "0x1123404", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000F8")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1122C9C", Offset = "0x1122C9C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60000F3")]
		public <TransitionCoroutine>d__16(int <>1__state) { }

		[Address(RVA = "0x1122EBC", Offset = "0x1122EBC", Length = "0x508")]
		[Token(Token = "0x60000F5")]
		private override bool MoveNext() { }

		[Address(RVA = "0x11233C4", Offset = "0x11233C4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000F6")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1123404", Offset = "0x1123404", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000F8")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x11233CC", Offset = "0x11233CC", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60000F7")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1122EB8", Offset = "0x1122EB8", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60000F4")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000166")]
	public List<RectTransform> Pages; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000167")]
	public int CurrentPage; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x4000168")]
	public float PageTransitionDuration; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000169")]
	public AnimationCurve TransitionCurve; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400016A")]
	public Color ActiveColor; //Field offset: 0x38
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400016B")]
	public Color InactiveColor; //Field offset: 0x48
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x400016C")]
	public bool SoundActive; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x400016D")]
	protected Vector3 _position; //Field offset: 0x5C
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x400016E")]
	protected List<Pagination> _paginations; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400016F")]
	protected Coroutine _transitionCoroutine; //Field offset: 0x70

	[Address(RVA = "0x1122EA0", Offset = "0x1122EA0", Length = "0x18")]
	[Token(Token = "0x60000F2")]
	public V2DemoManager() { }

	[Address(RVA = "0x11223B4", Offset = "0x11223B4", Length = "0x500")]
	[Token(Token = "0x60000E8")]
	protected override void Initialization() { }

	[Address(RVA = "0x11228F4", Offset = "0x11228F4", Length = "0x8C")]
	[Token(Token = "0x60000EA")]
	public override void NextPage() { }

	[Address(RVA = "0x11228B4", Offset = "0x11228B4", Length = "0x40")]
	[Token(Token = "0x60000E9")]
	public override void PreviousPage() { }

	[Address(RVA = "0x1122980", Offset = "0x1122980", Length = "0x1D8")]
	[Token(Token = "0x60000EB")]
	protected override void SetCurrentPage() { }

	[Address(RVA = "0x11223A8", Offset = "0x11223A8", Length = "0xC")]
	[Token(Token = "0x60000E7")]
	protected override void Start() { }

	[Address(RVA = "0x1122B58", Offset = "0x1122B58", Length = "0xBC")]
	[Token(Token = "0x60000EC")]
	protected override void Transition(int previous, int next, bool goingRight) { }

	[Address(RVA = "0x1122C14", Offset = "0x1122C14", Length = "0x88")]
	[IteratorStateMachine(typeof(<TransitionCoroutine>d__16))]
	[Token(Token = "0x60000ED")]
	protected override IEnumerator TransitionCoroutine(int previous, int next, bool goingRight) { }

	[Address(RVA = "0x1122D38", Offset = "0x1122D38", Length = "0x74")]
	[Token(Token = "0x60000EF")]
	public override void TurnHapticsOff() { }

	[Address(RVA = "0x1122CC4", Offset = "0x1122CC4", Length = "0x74")]
	[Token(Token = "0x60000EE")]
	public override void TurnHapticsOn() { }

	[Address(RVA = "0x1122E28", Offset = "0x1122E28", Length = "0x78")]
	[Token(Token = "0x60000F1")]
	public override void TurnSoundsOff() { }

	[Address(RVA = "0x1122DAC", Offset = "0x1122DAC", Length = "0x7C")]
	[Token(Token = "0x60000F0")]
	public override void TurnSoundsOn() { }

}

