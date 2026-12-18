//Type is in global namespace

[Token(Token = "0x200021A")]
public class ItemMoving : Screamer
{
	[CompilerGenerated]
	[Token(Token = "0x200021B")]
	private sealed class <>c
	{
		[Token(Token = "0x40008CB")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40008CC")]
		public static Func<Boolean, Boolean> <>9__5_0; //Field offset: 0x8

		[Address(RVA = "0xE82374", Offset = "0xE82374", Length = "0x5C")]
		[Token(Token = "0x6000B60")]
		private static <>c() { }

		[Address(RVA = "0xE823D0", Offset = "0xE823D0", Length = "0x8")]
		[Token(Token = "0x6000B61")]
		public <>c() { }

		[Address(RVA = "0xE823D8", Offset = "0xE823D8", Length = "0x8")]
		[Token(Token = "0x6000B62")]
		internal bool <Start>b__5_0(bool x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200021C")]
	private sealed class <MakeFallSound>d__7 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008CD")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008CE")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008CF")]
		public ItemMoving <>4__this; //Field offset: 0x20

		[Token(Token = "0x170001C7")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE824CC", Offset = "0xE824CC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B66")]
			private get { } //Length: 8
		}

		[Token(Token = "0x170001C8")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE8250C", Offset = "0xE8250C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000B68")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE82344", Offset = "0xE82344", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000B63")]
		public <MakeFallSound>d__7(int <>1__state) { }

		[Address(RVA = "0xE823E4", Offset = "0xE823E4", Length = "0xE8")]
		[Token(Token = "0x6000B65")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE824CC", Offset = "0xE824CC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B66")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE8250C", Offset = "0xE8250C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000B68")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE824D4", Offset = "0xE824D4", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000B67")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE823E0", Offset = "0xE823E0", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000B64")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008C6")]
	public GameObject itemToMove; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40008C7")]
	public float thrustX; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x40008C8")]
	public float thrustY; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40008C9")]
	public float thrustZ; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x40008CA")]
	public float timeToWait; //Field offset: 0x3C

	[Address(RVA = "0xE8236C", Offset = "0xE8236C", Length = "0x8")]
	[Token(Token = "0x6000B5F")]
	public ItemMoving() { }

	[Address(RVA = "0xE822E4", Offset = "0xE822E4", Length = "0x60")]
	[IteratorStateMachine(typeof(<MakeFallSound>d__7))]
	[Token(Token = "0x6000B5E")]
	private IEnumerator MakeFallSound() { }

	[Address(RVA = "0xE821A4", Offset = "0xE821A4", Length = "0x140")]
	[Token(Token = "0x6000B5D")]
	private void OnTriggerEnter(Collider collider) { }

	[Address(RVA = "0xE82050", Offset = "0xE82050", Length = "0x154")]
	[Token(Token = "0x6000B5C")]
	public virtual void Start() { }

}

