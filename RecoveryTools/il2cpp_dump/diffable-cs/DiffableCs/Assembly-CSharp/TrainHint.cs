//Type is in global namespace

[Token(Token = "0x2000094")]
public class TrainHint : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x2000095")]
	private sealed class <TrainHornFog>d__8 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002A3")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40002A4")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40002A5")]
		public TrainHint <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000069")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE28728", Offset = "0xE28728", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002C3")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700006A")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE28768", Offset = "0xE28768", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60002C5")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE2860C", Offset = "0xE2860C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60002C0")]
		public <TrainHornFog>d__8(int <>1__state) { }

		[Address(RVA = "0xE28640", Offset = "0xE28640", Length = "0xE8")]
		[Token(Token = "0x60002C2")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE28728", Offset = "0xE28728", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002C3")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE28768", Offset = "0xE28768", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60002C5")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE28730", Offset = "0xE28730", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60002C4")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE2863C", Offset = "0xE2863C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60002C1")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400029F")]
	private bool _isQuitting; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40002A0")]
	private Coroutine _trainFog; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002A1")]
	public AudioSource horn; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002A2")]
	public ParticleSystem trainFog; //Field offset: 0x38

	[Address(RVA = "0xE28634", Offset = "0xE28634", Length = "0x8")]
	[Token(Token = "0x60002BF")]
	public TrainHint() { }

	[Address(RVA = "0xE282BC", Offset = "0xE282BC", Length = "0xC")]
	[Token(Token = "0x60002BA")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE28408", Offset = "0xE28408", Length = "0x158")]
	[Token(Token = "0x60002BC")]
	private void OnDisable() { }

	[Address(RVA = "0xE282C8", Offset = "0xE282C8", Length = "0x140")]
	[Token(Token = "0x60002BB")]
	private void OnEnable() { }

	[Address(RVA = "0xE28560", Offset = "0xE28560", Length = "0x4C")]
	[Token(Token = "0x60002BD")]
	private void OnTrainHint(bool isActive) { }

	[Address(RVA = "0xE285AC", Offset = "0xE285AC", Length = "0x60")]
	[IteratorStateMachine(typeof(<TrainHornFog>d__8))]
	[Token(Token = "0x60002BE")]
	private IEnumerator TrainHornFog() { }

}

