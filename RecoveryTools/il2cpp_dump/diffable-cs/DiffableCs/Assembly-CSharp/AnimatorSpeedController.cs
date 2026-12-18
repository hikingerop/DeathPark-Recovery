//Type is in global namespace

[Token(Token = "0x2000007")]
public class AnimatorSpeedController : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000008")]
	private sealed class <AnimatorSpeedBack>d__10 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000014")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000015")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000016")]
		public AnimatorSpeedController <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000003")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE0E258", Offset = "0xE0E258", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000015")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000004")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE0E298", Offset = "0xE0E298", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000017")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE0E17C", Offset = "0xE0E17C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000012")]
		public <AnimatorSpeedBack>d__10(int <>1__state) { }

		[Address(RVA = "0xE0E1B0", Offset = "0xE0E1B0", Length = "0xA8")]
		[Token(Token = "0x6000014")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE0E258", Offset = "0xE0E258", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000015")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE0E298", Offset = "0xE0E298", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000017")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE0E260", Offset = "0xE0E260", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000016")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE0E1AC", Offset = "0xE0E1AC", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000013")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400000C")]
	private Player _player; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400000D")]
	private Animator _animator; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400000E")]
	public float horizontalSpeed; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400000F")]
	public float animatorSpeed; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000010")]
	public float deltaAnimatorMax; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000011")]
	public float deltaSpeedMax; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000012")]
	public float animatorSpeedMin; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000013")]
	public float speedBackAnimator; //Field offset: 0x44

	[Address(RVA = "0xE0E1A4", Offset = "0xE0E1A4", Length = "0x8")]
	[Token(Token = "0x6000011")]
	public AnimatorSpeedController() { }

	[Address(RVA = "0xE0E11C", Offset = "0xE0E11C", Length = "0x60")]
	[IteratorStateMachine(typeof(<AnimatorSpeedBack>d__10))]
	[Token(Token = "0x6000010")]
	private IEnumerator AnimatorSpeedBack() { }

	[Address(RVA = "0xE0DFFC", Offset = "0xE0DFFC", Length = "0x8C")]
	[Token(Token = "0x600000E")]
	private void Start() { }

	[Address(RVA = "0xE0E088", Offset = "0xE0E088", Length = "0x94")]
	[Token(Token = "0x600000F")]
	private void Update() { }

}

