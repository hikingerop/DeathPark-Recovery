//Type is in global namespace

[Token(Token = "0x2000213")]
public class RateUsGlow : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000214")]
	private sealed class <Glow>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008A8")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008A9")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008AA")]
		public RateUsGlow <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40008AB")]
		private float <alpha>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x40008AC")]
		private float <speed>5__3; //Field offset: 0x2C

		[Token(Token = "0x170001C1")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE81474", Offset = "0xE81474", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B42")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001C2")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE814B4", Offset = "0xE814B4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B44")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE81218", Offset = "0xE81218", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000B3F")]
		public <Glow>d__4(int <>1__state) { }

		[Address(RVA = "0xE8124C", Offset = "0xE8124C", Length = "0x228")]
		[Token(Token = "0x6000B41")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE81474", Offset = "0xE81474", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B42")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE814B4", Offset = "0xE814B4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B44")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE8147C", Offset = "0xE8147C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000B43")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE81248", Offset = "0xE81248", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000B40")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008A5")]
	public float pause; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40008A6")]
	public float time; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008A7")]
	private Color _defaultColor; //Field offset: 0x28

	[Address(RVA = "0xE81240", Offset = "0xE81240", Length = "0x8")]
	[Token(Token = "0x6000B3E")]
	public RateUsGlow() { }

	[Address(RVA = "0xE811B8", Offset = "0xE811B8", Length = "0x60")]
	[IteratorStateMachine(typeof(<Glow>d__4))]
	[Token(Token = "0x6000B3D")]
	public IEnumerator Glow() { }

	[Address(RVA = "0xE81124", Offset = "0xE81124", Length = "0x94")]
	[Token(Token = "0x6000B3C")]
	private void Start() { }

}

