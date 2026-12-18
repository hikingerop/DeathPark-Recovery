//Type is in global namespace

[Token(Token = "0x200004C")]
public class EnemyEars : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200004D")]
	private sealed class <HearsTime>d__5 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40001AA")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40001AB")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40001AC")]
		public EnemyEars <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000033")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE1B9C0", Offset = "0xE1B9C0", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000162")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000034")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE1BA00", Offset = "0xE1BA00", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000164")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE1B8D4", Offset = "0xE1B8D4", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600015F")]
		public <HearsTime>d__5(int <>1__state) { }

		[Address(RVA = "0xE1B910", Offset = "0xE1B910", Length = "0xB0")]
		[Token(Token = "0x6000161")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE1B9C0", Offset = "0xE1B9C0", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000162")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE1BA00", Offset = "0xE1BA00", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000164")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE1B9C8", Offset = "0xE1B9C8", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000163")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE1B90C", Offset = "0xE1B90C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000160")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001A7")]
	private Enemy _enemy; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001A8")]
	private Coroutine _coroutine; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001A9")]
	private bool _isHearing; //Field offset: 0x30

	[Address(RVA = "0xE1B904", Offset = "0xE1B904", Length = "0x8")]
	[Token(Token = "0x600015E")]
	public EnemyEars() { }

	[Address(RVA = "0xE1B8FC", Offset = "0xE1B8FC", Length = "0x8")]
	[Token(Token = "0x600015D")]
	public bool HearsPlayer() { }

	[Address(RVA = "0xE1B874", Offset = "0xE1B874", Length = "0x60")]
	[IteratorStateMachine(typeof(<HearsTime>d__5))]
	[Token(Token = "0x600015C")]
	private IEnumerator HearsTime() { }

	[Address(RVA = "0xE1B7DC", Offset = "0xE1B7DC", Length = "0x98")]
	[Token(Token = "0x600015B")]
	private void OnTriggerEnter(Collider collider) { }

	[Address(RVA = "0xE1B77C", Offset = "0xE1B77C", Length = "0x60")]
	[Token(Token = "0x600015A")]
	private void Start() { }

}

