//Type is in global namespace

[Token(Token = "0x20000E1")]
public class HearbeatControl : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x20000E2")]
	private sealed class <PlayHeartbeat>d__13 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003D7")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40003D8")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40003D9")]
		public HearbeatControl <>4__this; //Field offset: 0x20

		[Token(Token = "0x170000A4")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE354F0", Offset = "0xE354F0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600042F")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170000A5")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE35530", Offset = "0xE35530", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000431")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE351EC", Offset = "0xE351EC", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600042C")]
		public <PlayHeartbeat>d__13(int <>1__state) { }

		[Address(RVA = "0xE352C0", Offset = "0xE352C0", Length = "0x230")]
		[Token(Token = "0x600042E")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE354F0", Offset = "0xE354F0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600042F")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE35530", Offset = "0xE35530", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000431")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE354F8", Offset = "0xE354F8", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000430")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE352BC", Offset = "0xE352BC", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600042D")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x20000E3")]
	private sealed class <SmoothStopHeartbeat>d__14 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40003DA")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40003DB")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40003DC")]
		public HearbeatControl <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x40003DD")]
		private int <time>5__2; //Field offset: 0x28

		[Token(Token = "0x170000A6")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE35754", Offset = "0xE35754", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000435")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170000A7")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE35794", Offset = "0xE35794", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000437")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE35274", Offset = "0xE35274", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000432")]
		public <SmoothStopHeartbeat>d__14(int <>1__state) { }

		[Address(RVA = "0xE3553C", Offset = "0xE3553C", Length = "0x218")]
		[Token(Token = "0x6000434")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE35754", Offset = "0xE35754", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000435")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE35794", Offset = "0xE35794", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000437")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE3575C", Offset = "0xE3575C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000436")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE35538", Offset = "0xE35538", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000433")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40003CC")]
	private Enemy _enemy; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40003CD")]
	private float _distanceToPlayer; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40003CE")]
	private bool _сlownIsNear; //Field offset: 0x2C
	[FieldOffset(Offset = "0x2D")]
	[Token(Token = "0x40003CF")]
	private bool _isPlaying; //Field offset: 0x2D
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40003D0")]
	private float _pause; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40003D1")]
	public float startDistance; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40003D2")]
	public float volume; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40003D3")]
	public float coefficientPause; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40003D4")]
	public float minPause; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x40003D5")]
	public float maxPause; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40003D6")]
	public AudioSource audioSource; //Field offset: 0x48

	[Address(RVA = "0xE3529C", Offset = "0xE3529C", Length = "0x8")]
	[Token(Token = "0x600042A")]
	public HearbeatControl() { }

	[Address(RVA = "0xE352A4", Offset = "0xE352A4", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x600042B")]
	private bool <SmoothStopHeartbeat>b__14_0() { }

	[Address(RVA = "0xE3518C", Offset = "0xE3518C", Length = "0x60")]
	[IteratorStateMachine(typeof(<PlayHeartbeat>d__13))]
	[Token(Token = "0x6000428")]
	private IEnumerator PlayHeartbeat() { }

	[Address(RVA = "0xE35214", Offset = "0xE35214", Length = "0x60")]
	[IteratorStateMachine(typeof(<SmoothStopHeartbeat>d__14))]
	[Token(Token = "0x6000429")]
	private IEnumerator SmoothStopHeartbeat() { }

	[Address(RVA = "0xE34F4C", Offset = "0xE34F4C", Length = "0x128")]
	[Token(Token = "0x6000426")]
	private void Start() { }

	[Address(RVA = "0xE35074", Offset = "0xE35074", Length = "0x118")]
	[Token(Token = "0x6000427")]
	private void Update() { }

}

