namespace MoreMountains.NiceVibrations;

[Token(Token = "0x200002A")]
public class MMUIShaker : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200002B")]
	private sealed class <Shake>d__7 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400015E")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400015F")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000160")]
		public MMUIShaker <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000161")]
		public float duration; //Field offset: 0x28

		[Token(Token = "0x17000013")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x1121E38", Offset = "0x1121E38", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000E1")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000014")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1121E78", Offset = "0x1121E78", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000E3")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1121C08", Offset = "0x1121C08", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60000DE")]
		public <Shake>d__7(int <>1__state) { }

		[Address(RVA = "0x1121D7C", Offset = "0x1121D7C", Length = "0xBC")]
		[Token(Token = "0x60000E0")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1121E38", Offset = "0x1121E38", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000E1")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1121E78", Offset = "0x1121E78", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000E3")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1121E40", Offset = "0x1121E40", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60000E2")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1121D78", Offset = "0x1121D78", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60000DF")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000158")]
	public float Intensity; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000159")]
	public float Sharpness; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x400015A")]
	public bool Shaking; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x400015B")]
	protected Vector3 _initialPosition; //Field offset: 0x2C
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400015C")]
	protected Vector3 _shakePosition; //Field offset: 0x38
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400015D")]
	protected RectTransform _rectTransform; //Field offset: 0x48

	[Address(RVA = "0x1121D70", Offset = "0x1121D70", Length = "0x8")]
	[Token(Token = "0x60000DD")]
	public MMUIShaker() { }

	[Address(RVA = "0x1121B98", Offset = "0x1121B98", Length = "0x70")]
	[IteratorStateMachine(typeof(<Shake>d__7))]
	[Token(Token = "0x60000DB")]
	public override IEnumerator Shake(float duration) { }

	[Address(RVA = "0x1121B1C", Offset = "0x1121B1C", Length = "0x7C")]
	[Token(Token = "0x60000DA")]
	protected override void Start() { }

	[Address(RVA = "0x1121C30", Offset = "0x1121C30", Length = "0x140")]
	[Token(Token = "0x60000DC")]
	protected override void Update() { }

}

