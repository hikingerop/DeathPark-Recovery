//Type is in global namespace

[Token(Token = "0x200021D")]
public class LampFall : Screamer
{
	[CompilerGenerated]
	[Token(Token = "0x200021E")]
	private sealed class <>c
	{
		[Token(Token = "0x40008D2")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40008D3")]
		public static Func<Boolean, Boolean> <>9__2_0; //Field offset: 0x8

		[Address(RVA = "0xE82824", Offset = "0xE82824", Length = "0x5C")]
		[Token(Token = "0x6000B6D")]
		private static <>c() { }

		[Address(RVA = "0xE82880", Offset = "0xE82880", Length = "0x8")]
		[Token(Token = "0x6000B6E")]
		public <>c() { }

		[Address(RVA = "0xE82888", Offset = "0xE82888", Length = "0x8")]
		[Token(Token = "0x6000B6F")]
		internal bool <Start>b__2_0(bool x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200021F")]
	private sealed class <LampFallSound>d__4 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008D4")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008D5")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008D6")]
		public LampFall <>4__this; //Field offset: 0x20

		[Token(Token = "0x170001C9")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE82974", Offset = "0xE82974", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B73")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001CA")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE829B4", Offset = "0xE829B4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B75")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE827F4", Offset = "0xE827F4", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000B70")]
		public <LampFallSound>d__4(int <>1__state) { }

		[Address(RVA = "0xE82894", Offset = "0xE82894", Length = "0xE0")]
		[Token(Token = "0x6000B72")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE82974", Offset = "0xE82974", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B73")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE829B4", Offset = "0xE829B4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B75")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE8297C", Offset = "0xE8297C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000B74")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE82890", Offset = "0xE82890", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000B71")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008D0")]
	private BoxCollider _boxCollider; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40008D1")]
	public GameObject lamp; //Field offset: 0x30

	[Address(RVA = "0xE8281C", Offset = "0xE8281C", Length = "0x8")]
	[Token(Token = "0x6000B6C")]
	public LampFall() { }

	[Address(RVA = "0xE82794", Offset = "0xE82794", Length = "0x60")]
	[IteratorStateMachine(typeof(<LampFallSound>d__4))]
	[Token(Token = "0x6000B6B")]
	private IEnumerator LampFallSound() { }

	[Address(RVA = "0xE826A0", Offset = "0xE826A0", Length = "0xF4")]
	[Token(Token = "0x6000B6A")]
	private void OnTriggerEnter(Collider collider) { }

	[Address(RVA = "0xE82514", Offset = "0xE82514", Length = "0x18C")]
	[Token(Token = "0x6000B69")]
	public virtual void Start() { }

}

